using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LostandFoundWeb.Pages.Staff;

public class PendingReport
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

public class ReviewRequestsModel : PageModel
{
    private readonly IConfiguration _config;
    public ReviewRequestsModel(IConfiguration config) => _config = config;

    public List<PendingReport> Reports { get; } = new();
    [TempData] public string? Message { get; set; }

    // Same query as Q3 in 03_ApplicationQueries.sql
    private const string PendingSql = @"
SELECT N'Lost' AS ReportType, r.LRID AS ReportID, r.[Date], r.[Time], r.Description,
       i.Item_Name, c.Category_Name, l.Building, u.FName + N' ' + u.LName AS ReportedBy
FROM Lost_item_report r
JOIN Item i ON i.IID = r.IID JOIN Category c ON c.CID = i.CID JOIN Location l ON l.LID = r.LID
LEFT JOIN Student s ON s.SID = r.SID LEFT JOIN [User] u ON u.UID = s.UID
WHERE r.[Status] = 'Pending'
UNION ALL
SELECT N'Found', r.FRID, r.[Date], r.[Time], r.Description,
       i.Item_Name, c.Category_Name, l.Building, u.FName + N' ' + u.LName
FROM Found_item_report r
JOIN Item i ON i.IID = r.IID JOIN Category c ON c.CID = i.CID JOIN Location l ON l.LID = r.LID
LEFT JOIN Student s ON s.SID = r.SID LEFT JOIN [User] u ON u.UID = s.UID
WHERE r.[Status] = 'Pending'
ORDER BY [Date], [Time];";

    public void OnGet()
    {
        using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
        conn.Open();
        using var cmd = new SqlCommand(PendingSql, conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            Reports.Add(new PendingReport
            {
                ReportType = r.GetString(0),
                ReportId = r.GetInt32(1),
                Date = r.GetDateTime(2),
                Description = r.IsDBNull(4) ? null : r.GetString(4),
                ItemName = r.GetString(5),
                CategoryName = r.GetString(6),
                Building = r.GetString(7),
                ReportedBy = r.IsDBNull(8) ? null : r.GetString(8)
            });
    }

    // Same update as Q4 in 03_ApplicationQueries.sql
    public IActionResult OnPost(string type, int id, string decision)
    {
        if (decision != "Approved" && decision != "Rejected") return BadRequest();
        string table, key;
        if (type == "Lost") { table = "Lost_item_report"; key = "LRID"; }
        else if (type == "Found") { table = "Found_item_report"; key = "FRID"; }
        else return BadRequest();

        using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
        conn.Open();

        // TODO Phase 2: use the logged-in staff member's UID instead of the first staff row.
        int staffUid;
        using (var s = new SqlCommand("SELECT MIN(UID) FROM Staff", conn))
        {
            var v = s.ExecuteScalar();
            if (v is not int uid) { Message = "No staff account found."; return RedirectToPage(); }
            staffUid = uid;
        }

        using var cmd = new SqlCommand(
            $"UPDATE {table} SET [Status] = @Status, Staff_UID = @Staff WHERE {key} = @Id AND [Status] = 'Pending'", conn);
        cmd.Parameters.AddWithValue("@Status", decision);
        cmd.Parameters.AddWithValue("@Staff", staffUid);
        cmd.Parameters.AddWithValue("@Id", id);
        Message = cmd.ExecuteNonQuery() == 1 ? $"Report {decision.ToLower()}." : "This report was already reviewed.";
        return RedirectToPage();
    }
}