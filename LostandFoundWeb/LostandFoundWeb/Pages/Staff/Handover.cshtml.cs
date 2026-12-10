using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LostandFoundWeb.Pages.Staff;

public class WaitingClaim
{
    public int ClaimId { get; set; }
    public string ItemName { get; set; } = "";
    public string Claimant { get; set; } = "";
}

public class RecentHandover
{
    public DateTime Date { get; set; }
    public TimeSpan Time { get; set; }
    public string ItemName { get; set; } = "";
    public string Claimant { get; set; } = "";
}

public class HandoverModel : PageModel
{
    private readonly IConfiguration _config;
    public HandoverModel(IConfiguration config) => _config = config;

    [TempData] public string? Message { get; set; }
    public List<WaitingClaim> Waiting { get; } = new();
    public List<RecentHandover> Recent { get; } = new();

    // Same queries as Q5 in 03_ApplicationQueries.sql
    private const string WaitingSql = @"
SELECT cr.CRID, i.Item_Name, u.FName + N' ' + u.LName
FROM Claim_request cr
JOIN Found_item_report f ON f.FRID = cr.FRID
JOIN Item i ON i.IID = f.IID
JOIN Student s ON s.SID = cr.SID
JOIN [User] u ON u.UID = s.UID
WHERE cr.[Status] = 'Approved' AND cr.HID IS NULL
ORDER BY cr.[Date];";

    private const string RecentSql = @"
SELECT TOP 10 h.[Date], h.[Time], i.Item_Name, u.FName + N' ' + u.LName
FROM Handover_report h
JOIN Claim_request cr ON cr.CRID = h.CRID
JOIN Found_item_report f ON f.FRID = cr.FRID
JOIN Item i ON i.IID = f.IID
JOIN Student s ON s.SID = cr.SID
JOIN [User] u ON u.UID = s.UID
ORDER BY h.[Date] DESC, h.[Time] DESC;";

    public void OnGet()
    {
        using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
        conn.Open();

        using (var cmd = new SqlCommand(WaitingSql, conn))
        using (var r = cmd.ExecuteReader())
            while (r.Read())
                Waiting.Add(new WaitingClaim { ClaimId = r.GetInt32(0), ItemName = r.GetString(1), Claimant = r.GetString(2) });

        using (var cmd = new SqlCommand(RecentSql, conn))
        using (var r = cmd.ExecuteReader())
            while (r.Read())
                Recent.Add(new RecentHandover { Date = r.GetDateTime(0), Time = r.GetTimeSpan(1), ItemName = r.GetString(2), Claimant = r.GetString(3) });
    }

    public IActionResult OnPost(int claimId, DateTime handoverDate, TimeSpan handoverTime)
    {
        using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            int? hid;
            using (var cmd = new SqlCommand(@"
INSERT INTO Handover_report ([Date], [Time], CRID)
OUTPUT INSERTED.HID
SELECT @Date, @Time, CRID FROM Claim_request
WHERE CRID = @CRID AND [Status] = 'Approved' AND HID IS NULL;", conn, tx))
            {
                cmd.Parameters.Add(new SqlParameter("@Date", SqlDbType.Date) { Value = handoverDate.Date });
                cmd.Parameters.Add(new SqlParameter("@Time", SqlDbType.Time) { Value = new TimeSpan(handoverTime.Hours, handoverTime.Minutes, 0) });
                cmd.Parameters.AddWithValue("@CRID", claimId);
                hid = cmd.ExecuteScalar() as int?;
            }

            if (hid is null)
            {
                tx.Rollback();
                Message = "This claim is not approved or was already handed over.";
                return RedirectToPage();
            }

            using (var cmd = new SqlCommand("UPDATE Claim_request SET HID = @HID WHERE CRID = @CRID", conn, tx))
            {
                cmd.Parameters.AddWithValue("@HID", hid.Value);
                cmd.Parameters.AddWithValue("@CRID", claimId);
                cmd.ExecuteNonQuery();
            }

            using (var cmd = new SqlCommand(@"
UPDATE Item SET [Status] = 'Claimed'
WHERE IID = (SELECT f.IID FROM Claim_request cr
             JOIN Found_item_report f ON f.FRID = cr.FRID
             WHERE cr.CRID = @CRID);", conn, tx))
            {
                cmd.Parameters.AddWithValue("@CRID", claimId);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
            Message = "Handover recorded.";
        }
        catch
        {
            tx.Rollback();
            throw;
        }
        return RedirectToPage();
    }
}
