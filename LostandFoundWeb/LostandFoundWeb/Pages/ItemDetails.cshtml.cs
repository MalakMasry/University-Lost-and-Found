using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LostandFoundWeb.Pages;

public class ItemDetailsModel : PageModel
{
    private readonly IConfiguration _config;
    public ItemDetailsModel(IConfiguration config) => _config = config;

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

    public IActionResult OnGet()
    {
        // Only these two values are ever put into the SQL text.
        string table, key;
        if (Type == "Lost") { table = "Lost_item_report"; key = "LRID"; }
        else if (Type == "Found") { table = "Found_item_report"; key = "FRID"; }
        else return NotFound();

        // Same query as Q2 in 03_ApplicationQueries.sql
        var sql = $@"
SELECT r.[Date], r.[Time], r.[Status], r.Description,
       i.Item_Name, i.Item_Desc, i.[Status], c.Category_Name,
       l.Building + ISNULL(N' - Floor ' + l.[Floor], N'') + ISNULL(N' - Zone ' + l.Zone, N'') + ISNULL(N' - Room ' + l.Room_number, N''),
       u.FName,
       (SELECT TOP 1 cr.[Status] FROM Claim_request cr
        WHERE cr.{key} = r.{key} ORDER BY cr.[Date] DESC, cr.[Time] DESC)
FROM {table} r
JOIN Item i     ON i.IID = r.IID
JOIN Category c ON c.CID = i.CID
JOIN Location l ON l.LID = r.LID
LEFT JOIN Student s ON s.SID = r.SID
LEFT JOIN [User] u  ON u.UID = s.UID
WHERE r.{key} = @Id";

        using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
        conn.Open();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", Id);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return NotFound();

        ReportDate = r.GetDateTime(0);
        ReportTime = r.GetTimeSpan(1);
        ReportStatus = r.GetString(2);
        Description = r.IsDBNull(3) ? null : r.GetString(3);
        ItemName = r.GetString(4);
        ItemDesc = r.IsDBNull(5) ? null : r.GetString(5);
        ItemStatus = r.GetString(6);
        CategoryName = r.GetString(7);
        LocationText = r.GetString(8);
        ReportedBy = r.IsDBNull(9) ? null : r.GetString(9);
        LatestClaimStatus = r.IsDBNull(10) ? null : r.GetString(10);
        return Page();
    }
}