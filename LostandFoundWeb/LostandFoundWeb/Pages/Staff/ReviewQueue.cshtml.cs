using System.Data;
using LostandFoundWeb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace LostandFoundWeb.Pages.Staff;

public class QueueReport
{
    public string ReportType { get; set; } = "";
    public int ReportId { get; set; }
    public DateTime Date { get; set; }
    public string? Description { get; set; }
    public string ItemName { get; set; } = "";
    public string CategoryName { get; set; } = "";
    public string Building { get; set; } = "";
    public string? ReportedBy { get; set; }
}

public class QueueClaim
{
    public int ClaimId { get; set; }
    public DateTime Date { get; set; }
    public string Proof { get; set; } = "";
    public string ItemName { get; set; } = "";
    public string? ItemDesc { get; set; }
    public string CategoryName { get; set; } = "";
    public DateTime FoundDate { get; set; }
    public string Building { get; set; } = "";
    public string Claimant { get; set; } = "";
    public string Email { get; set; } = "";
    public string? Phone { get; set; }
}

public class ReviewQueueModel : StaffPageModel
{
    private readonly DbHelper _db;
    public ReviewQueueModel(DbHelper db) => _db = db;

    [TempData] public string? Message { get; set; }
    public List<QueueReport> Reports { get; } = new();
    public List<QueueClaim> Claims { get; } = new();

    private const string ReportSql = @"
SELECT N'Lost' AS ReportType, R.LRID AS ReportID, R.[Date], R.[Time], R.Description,
       I.Item_Name, CT.Category_Name, L.Building, U.FName + N' ' + U.LName AS ReportedBy
FROM Lost_item_report R
INNER JOIN Item I ON R.IID = I.IID
INNER JOIN Category CT ON I.CID = CT.CID
INNER JOIN Location L ON R.LID = L.LID
LEFT OUTER JOIN Student S ON R.SID = S.SID
LEFT OUTER JOIN [User] U ON S.UID = U.UID
WHERE R.[Status] = 'Pending'
UNION ALL
SELECT N'Found', F.FRID, F.[Date], F.[Time], F.Description,
       I.Item_Name, CT.Category_Name, L.Building, U.FName + N' ' + U.LName
FROM Found_item_report F
INNER JOIN Item I ON F.IID = I.IID
INNER JOIN Category CT ON I.CID = CT.CID
INNER JOIN Location L ON F.LID = L.LID
LEFT OUTER JOIN Student S ON F.SID = S.SID
LEFT OUTER JOIN [User] U ON S.UID = U.UID
WHERE F.[Status] = 'Pending'
ORDER BY [Date], [Time];";

    private const string ClaimSql = @"
SELECT C.CRID, C.[Date], C.Proof, I.Item_Name, I.Item_Desc, CT.Category_Name,
       F.[Date] AS FoundDate, L.Building,
       U.FName + N' ' + U.LName AS Claimant, U.Email, U.Phone_Number
FROM Claim_request C
INNER JOIN Found_item_report F ON C.FRID = F.FRID
INNER JOIN Item I ON F.IID = I.IID
INNER JOIN Category CT ON I.CID = CT.CID
INNER JOIN Location L ON F.LID = L.LID
INNER JOIN Student S ON C.SID = S.SID
INNER JOIN [User] U ON S.UID = U.UID
WHERE C.[Status] = 'Pending'
ORDER BY C.[Date], C.[Time];";

    public IActionResult OnGet()
    {
        var guard = RequireStaff();
        if (guard != null) return guard;

        foreach (DataRow r in _db.ExecuteQuery(ReportSql).Rows)
        {
            Reports.Add(new QueueReport
            {
                ReportType = r["ReportType"].ToString() ?? "",
                ReportId = Convert.ToInt32(r["ReportID"]),
                Date = Convert.ToDateTime(r["Date"]),
                Description = r["Description"] as string,
                ItemName = r["Item_Name"].ToString() ?? "",
                CategoryName = r["Category_Name"].ToString() ?? "",
                Building = r["Building"].ToString() ?? "",
                ReportedBy = r["ReportedBy"] as string
            });
        }

        foreach (DataRow r in _db.ExecuteQuery(ClaimSql).Rows)
        {
            Claims.Add(new QueueClaim
            {
                ClaimId = Convert.ToInt32(r["CRID"]),
                Date = Convert.ToDateTime(r["Date"]),
                Proof = r["Proof"].ToString() ?? "",
                ItemName = r["Item_Name"].ToString() ?? "",
                ItemDesc = r["Item_Desc"] as string,
                CategoryName = r["Category_Name"].ToString() ?? "",
                FoundDate = Convert.ToDateTime(r["FoundDate"]),
                Building = r["Building"].ToString() ?? "",
                Claimant = r["Claimant"].ToString() ?? "",
                Email = r["Email"].ToString() ?? "",
                Phone = r["Phone_Number"] as string
            });
        }
        return Page();
    }

    public IActionResult OnPostApprove(string type, int id) => Decide(type, id, "Approved");
    public IActionResult OnPostReject(string type, int id) => Decide(type, id, "Rejected");

    
    private IActionResult Decide(string type, int id, string status)
    {
        var guard = RequireStaff();
        if (guard != null) return guard;

        string table, key, label;
        switch (type)
        {
            case "Lost":  table = "Lost_item_report";  key = "LRID"; label = "Lost report";  break;
            case "Found": table = "Found_item_report"; key = "FRID"; label = "Found report"; break;
            case "Claim": table = "Claim_request";     key = "CRID"; label = "Claim";        break;
            default: return BadRequest();
        }

        using SqlConnection conn = _db.GetConnection();
        conn.Open();
        using SqlTransaction tx = conn.BeginTransaction();
        try
        {
            
            if (type == "Claim" && status == "Approved")
            {
                using var check = new SqlCommand(@"
SELECT COUNT(*) FROM Claim_request C
INNER JOIN Found_item_report F ON C.FRID = F.FRID
INNER JOIN Item I ON F.IID = I.IID
WHERE C.CRID = @Id AND I.[Status] = 'Claimed';", conn, tx);
                check.Parameters.AddWithValue("@Id", id);
                if ((int)check.ExecuteScalar()! > 0)
                {
                    tx.Rollback();
                    Message = "This item was already handed over, so the claim cannot be approved.";
                    return RedirectToPage();
                }
            }

        
            int alid;
            using (var cmd = new SqlCommand("INSERT INTO Audit_log OUTPUT INSERTED.ALID DEFAULT VALUES;", conn, tx))
                alid = (int)cmd.ExecuteScalar()!;

            
            int rows;
            using (var cmd = new SqlCommand(
                $"UPDATE {table} SET [Status] = @Status, Staff_UID = @Staff, ALID = @ALID WHERE {key} = @Id AND [Status] = 'Pending'",
                conn, tx))
            {
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@Staff", StaffUid);
                cmd.Parameters.AddWithValue("@ALID", alid);
                cmd.Parameters.AddWithValue("@Id", id);
                rows = cmd.ExecuteNonQuery();
            }

            if (rows != 1)
            {
                tx.Rollback();   
                Message = $"{label} was already reviewed.";
                return RedirectToPage();
            }

            tx.Commit();
            Message = $"{label} {status.ToLower()}.";
        }
        catch
        {
            tx.Rollback();
            throw;
        }
        return RedirectToPage();
    }
}
