using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LostandFoundWeb.Pages;

public record Option(int Id, string Text);

public class BrowseRow
{
    public string ReportType { get; set; } = "";
    public int ReportId { get; set; }
    public DateTime Date { get; set; }
    public string ItemName { get; set; } = "";
    public string? ItemDesc { get; set; }
    public string ItemStatus { get; set; } = "";
    public string CategoryName { get; set; } = "";
    public string LocationText { get; set; } = "";
}

public class IndexModel : PageModel
{
    private readonly IConfiguration _config;
    public IndexModel(IConfiguration config) => _config = config;

    [BindProperty(SupportsGet = true)] public int? CategoryId { get; set; }
    [BindProperty(SupportsGet = true)] public int? LocationId { get; set; }
    [BindProperty(SupportsGet = true)] public string? ItemStatus { get; set; }
    [BindProperty(SupportsGet = true)] public string? ReportType { get; set; }
    [BindProperty(SupportsGet = true)] public string? Keyword { get; set; }

    public List<Option> Categories { get; } = new();
    public List<Option> Locations { get; } = new();
    public List<BrowseRow> Rows { get; } = new();

    private const string LocationExpr =
        "l.Building + ISNULL(N' - Floor ' + l.[Floor], N'') + ISNULL(N' - Zone ' + l.Zone, N'') + ISNULL(N' - Room ' + l.Room_number, N'')";

    // Same query as Q1 in 03_ApplicationQueries.sql
    private static readonly string BrowseSql = $@"
SELECT ReportType, ReportID, [Date], ItemName, ItemDesc, ItemStatus, CategoryName, LocationText
FROM (
    SELECT N'Lost' AS ReportType, r.LRID AS ReportID, r.[Date] AS [Date],
           i.Item_Name AS ItemName, i.Item_Desc AS ItemDesc, i.[Status] AS ItemStatus,
           c.CID AS CID, c.Category_Name AS CategoryName, l.LID AS LID, {LocationExpr} AS LocationText
    FROM Lost_item_report r
    JOIN Item i ON i.IID = r.IID JOIN Category c ON c.CID = i.CID JOIN Location l ON l.LID = r.LID
    WHERE r.[Status] = 'Approved'
    UNION ALL
    SELECT N'Found', r.FRID, r.[Date], i.Item_Name, i.Item_Desc, i.[Status],
           c.CID, c.Category_Name, l.LID, {LocationExpr}
    FROM Found_item_report r
    JOIN Item i ON i.IID = r.IID JOIN Category c ON c.CID = i.CID JOIN Location l ON l.LID = r.LID
    WHERE r.[Status] = 'Approved'
) AS x
WHERE (@CID IS NULL OR CID = @CID)
  AND (@LID IS NULL OR LID = @LID)
  AND (@ItemStatus IS NULL OR ItemStatus = @ItemStatus)
  AND (@ReportType IS NULL OR ReportType = @ReportType)
  AND (@Keyword IS NULL OR CHARINDEX(@Keyword, ItemName) > 0 OR CHARINDEX(@Keyword, ItemDesc) > 0)
ORDER BY [Date] DESC;";

    private static SqlParameter P(string name, SqlDbType type, object? value) =>
        new(name, type) { Value = value ?? DBNull.Value };

    public void OnGet()
    {
        using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
        conn.Open();

        using (var cmd = new SqlCommand("SELECT CID, Category_Name FROM Category ORDER BY Category_Name", conn))
        using (var r = cmd.ExecuteReader())
            while (r.Read()) Categories.Add(new Option(r.GetInt32(0), r.GetString(1)));

        var locSql = $"SELECT l.LID, {LocationExpr} FROM Location l ORDER BY l.Building, l.[Floor], l.Zone, l.Room_number";
        using (var cmd = new SqlCommand(locSql, conn))
        using (var r = cmd.ExecuteReader())
            while (r.Read()) Locations.Add(new Option(r.GetInt32(0), r.GetString(1)));

        using (var cmd = new SqlCommand(BrowseSql, conn))
        {
            cmd.Parameters.Add(P("@CID", SqlDbType.Int, CategoryId));
            cmd.Parameters.Add(P("@LID", SqlDbType.Int, LocationId));
            cmd.Parameters.Add(P("@ItemStatus", SqlDbType.NVarChar, string.IsNullOrEmpty(ItemStatus) ? null : ItemStatus));
            cmd.Parameters.Add(P("@ReportType", SqlDbType.NVarChar, string.IsNullOrEmpty(ReportType) ? null : ReportType));
            cmd.Parameters.Add(P("@Keyword", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(Keyword) ? null : Keyword.Trim()));
            using var r = cmd.ExecuteReader();
            while (r.Read())
                Rows.Add(new BrowseRow
                {
                    ReportType = r.GetString(0),
                    ReportId = r.GetInt32(1),
                    Date = r.GetDateTime(2),
                    ItemName = r.GetString(3),
                    ItemDesc = r.IsDBNull(4) ? null : r.GetString(4),
                    ItemStatus = r.GetString(5),
                    CategoryName = r.GetString(6),
                    LocationText = r.GetString(7)
                });
        }
    }
}
