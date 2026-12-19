using System.Data;
using LostandFoundWeb.Data;
using Microsoft.AspNetCore.Mvc;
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

public class HandoverModel : StaffPageModel
{
    private readonly DbHelper _db;
    public HandoverModel(DbHelper db) => _db = db;

    [TempData] public string? Message { get; set; }
    public List<WaitingClaim> Waiting { get; } = new();
    public List<RecentHandover> Recent { get; } = new();

    private const string WaitingSql = @"
SELECT C.CRID, I.Item_Name, U.FName + N' ' + U.LName AS Claimant
FROM Claim_request C
INNER JOIN Found_item_report F ON C.FRID = F.FRID
INNER JOIN Item I ON F.IID = I.IID
INNER JOIN Student S ON C.SID = S.SID
INNER JOIN [User] U ON S.UID = U.UID
WHERE C.[Status] = 'Approved' AND C.HID IS NULL
ORDER BY C.[Date];";

    private const string RecentSql = @"
SELECT TOP 10 H.[Date], H.[Time], I.Item_Name, U.FName + N' ' + U.LName AS Claimant
FROM Handover_report H
INNER JOIN Claim_request C ON H.CRID = C.CRID
INNER JOIN Found_item_report F ON C.FRID = F.FRID
INNER JOIN Item I ON F.IID = I.IID
INNER JOIN Student S ON C.SID = S.SID
INNER JOIN [User] U ON S.UID = U.UID
ORDER BY H.[Date] DESC, H.[Time] DESC;";

    public IActionResult OnGet()
    {
        var guard = RequireStaff();
        if (guard != null) return guard;

        foreach (DataRow r in _db.ExecuteQuery(WaitingSql).Rows)
            Waiting.Add(new WaitingClaim
            {
                ClaimId = Convert.ToInt32(r["CRID"]),
                ItemName = r["Item_Name"].ToString() ?? "",
                Claimant = r["Claimant"].ToString() ?? ""
            });

        foreach (DataRow r in _db.ExecuteQuery(RecentSql).Rows)
            Recent.Add(new RecentHandover
            {
                Date = Convert.ToDateTime(r["Date"]),
                Time = (TimeSpan)r["Time"],
                ItemName = r["Item_Name"].ToString() ?? "",
                Claimant = r["Claimant"].ToString() ?? ""
            });

        return Page();
    }

    public IActionResult OnPost(int claimId, DateTime handoverDate, TimeSpan handoverTime)
    {
        var guard = RequireStaff();
        if (guard != null) return guard;

        if (claimId <= 0 || handoverDate.Year < 2000)
        {
            Message = "Choose a claim and enter a valid date and time.";
            return RedirectToPage();
        }
        if (handoverDate.Date > DateTime.Today)
        {
            Message = "The handover date cannot be in the future.";
            return RedirectToPage();
        }

        using SqlConnection conn = _db.GetConnection();
        conn.Open();
        using SqlTransaction tx = conn.BeginTransaction();
        try
        {

            int alid;
            using (var cmd = new SqlCommand("INSERT INTO Audit_log OUTPUT INSERTED.ALID DEFAULT VALUES;", conn, tx))
                alid = (int)cmd.ExecuteScalar()!;


            int? hid;
            using (var cmd = new SqlCommand(@"
INSERT INTO Handover_report ([Date], [Time], ALID, CRID)
OUTPUT INSERTED.HID
SELECT @Date, @Time, @ALID, CRID FROM Claim_request
WHERE CRID = @CRID AND [Status] = 'Approved' AND HID IS NULL;", conn, tx))
            {
                cmd.Parameters.Add(new SqlParameter("@Date", SqlDbType.Date) { Value = handoverDate.Date });
                cmd.Parameters.Add(new SqlParameter("@Time", SqlDbType.Time) { Value = new TimeSpan(handoverTime.Hours, handoverTime.Minutes, 0) });
                cmd.Parameters.AddWithValue("@ALID", alid);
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
WHERE IID = (SELECT F.IID FROM Claim_request C
             INNER JOIN Found_item_report F ON C.FRID = F.FRID
             WHERE C.CRID = @CRID);", conn, tx))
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