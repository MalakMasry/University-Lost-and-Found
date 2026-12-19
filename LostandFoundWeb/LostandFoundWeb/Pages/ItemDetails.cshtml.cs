using System.Data;
using LostandFoundWeb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LostandFoundWeb.Pages;

public class ItemDetailsModel : PageModel
{
    private readonly DbHelper _db;
    public ItemDetailsModel(DbHelper db) => _db = db;

    [BindProperty(SupportsGet = true)] public string? Type { get; set; }   // "Lost" or "Found"
    [BindProperty(SupportsGet = true)] public int Id { get; set; }

    public DateTime ReportDate { get; set; }
    public TimeSpan ReportTime { get; set; }
    public string ReportStatus { get; set; } = "";
    public string? Description { get; set; }
    public string ItemName { get; set; } = "";
    public string? ItemDesc { get; set; }
    public string ItemStatus { get; set; } = "";
    public string CategoryName { get; set; } = "";
    public string LocationText { get; set; } = "";
    public string? ReportedBy { get; set; }
    public string? LatestClaimStatus { get; set; }

    public bool IsLoggedIn { get; set; }
    public bool IsClaimable { get; set; }   // the item can still be claimed by someone
    public bool CanClaim { get; set; }      // the logged-in student can claim it

    public IActionResult OnGet()
    {
        // Only these two values are ever put into the SQL text.
        string table, key;
        if (Type == "Lost") { table = "Lost_item_report"; key = "LRID"; }
        else if (Type == "Found") { table = "Found_item_report"; key = "FRID"; }
        else return NotFound();

        string sql = $@"
SELECT r.[Date] AS ReportDate, r.[Time] AS ReportTime, r.[Status] AS ReportStatus,
       r.Description, r.SID AS ReporterSID,
       i.Item_Name, i.Item_Desc, i.[Status] AS ItemStatus, c.Category_Name,
       l.Building + ISNULL(N' - Floor ' + l.[Floor], N'') + ISNULL(N' - Zone ' + l.Zone, N'') + ISNULL(N' - Room ' + l.Room_number, N'') AS LocationText,
       u.FName AS ReportedBy,
       (SELECT TOP 1 cr.[Status] FROM Claim_request cr
        WHERE cr.{key} = r.{key} ORDER BY cr.[Date] DESC, cr.[Time] DESC) AS LatestClaimStatus,
       (SELECT COUNT(*) FROM Claim_request cr
        WHERE cr.{key} = r.{key} AND cr.[Status] = 'Approved') AS ApprovedClaims,
       (SELECT COUNT(*) FROM Claim_request cr
        WHERE cr.{key} = r.{key} AND cr.[Status] = 'Pending' AND cr.SID = @SID) AS MyPendingClaims
FROM {table} r
JOIN Item i     ON i.IID = r.IID
JOIN Category c ON c.CID = i.CID
JOIN Location l ON l.LID = r.LID
LEFT JOIN Student s ON s.SID = r.SID
LEFT JOIN [User] u  ON u.UID = s.UID
WHERE r.{key} = @Id;";

        string? role = HttpContext.Session.GetString("UserRole");
        int? sid = HttpContext.Session.GetInt32("StudentSID");
        IsLoggedIn = HttpContext.Session.GetInt32("UserUID") != null;

        SqlParameter[] parameters =
        {
            new SqlParameter("@Id", SqlDbType.Int) { Value = Id },
            new SqlParameter("@SID", SqlDbType.Int) { Value = (object?)sid ?? DBNull.Value }
        };
        DataTable result = _db.ExecuteQuery(sql, parameters);
        if (result.Rows.Count == 0) return NotFound();
        DataRow row = result.Rows[0];

        ReportStatus = (string)row["ReportStatus"];
        bool isMyReport = sid != null && row["ReporterSID"] != DBNull.Value && (int)row["ReporterSID"] == sid;

        // Reports that are not approved yet are private: only the reporter, staff and admins see them.
        if (ReportStatus != "Approved" && !isMyReport && role != "Staff" && role != "Admin")
            return NotFound();

        ReportDate = (DateTime)row["ReportDate"];
        ReportTime = (TimeSpan)row["ReportTime"];
        Description = row["Description"] as string;
        ItemName = (string)row["Item_Name"];
        ItemDesc = row["Item_Desc"] as string;
        ItemStatus = (string)row["ItemStatus"];
        CategoryName = (string)row["Category_Name"];
        LocationText = (string)row["LocationText"];
        ReportedBy = row["ReportedBy"] as string;
        LatestClaimStatus = row["LatestClaimStatus"] as string;

        IsClaimable = Type == "Found" && ReportStatus == "Approved"
                      && ItemStatus == "Unclaimed" && (int)row["ApprovedClaims"] == 0;
        CanClaim = IsClaimable && sid != null && !isMyReport && (int)row["MyPendingClaims"] == 0;
        return Page();
    }
}
