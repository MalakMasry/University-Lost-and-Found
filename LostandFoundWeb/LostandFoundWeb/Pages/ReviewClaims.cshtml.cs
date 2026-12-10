using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LostandFoundWeb.Pages.Staff;

public class PendingClaim
{
    public int ClaimId { get; set; }
    public DateTime Date { get; set; }
    public string ItemName { get; set; } = "";
    public string Claimant { get; set; } = "";
}

public class ClaimDetail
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

public class ReviewClaimsModel : PageModel
{
    private readonly IConfiguration _config;
    public ReviewClaimsModel(IConfiguration config) => _config = config;

    [BindProperty(SupportsGet = true)] public int? Id { get; set; }
    [TempData] public string? Message { get; set; }

    public List<PendingClaim> Claims { get; } = new();
    public ClaimDetail? Selected { get; private set; }

    // Same queries as Q3 in 03_ApplicationQueries.sql
    private const string ListSql = @"
SELECT cr.CRID, cr.[Date], i.Item_Name, u.FName + N' ' + u.LName
FROM Claim_request cr
JOIN Found_item_report f ON f.FRID = cr.FRID
JOIN Item i ON i.IID = f.IID
JOIN Student s ON s.SID = cr.SID
JOIN [User] u ON u.UID = s.UID
WHERE cr.[Status] = 'Pending'
ORDER BY cr.[Date], cr.[Time];";

    private const string DetailSql = @"
SELECT cr.CRID, cr.[Date], cr.Proof, i.Item_Name, i.Item_Desc, c.Category_Name,
       f.[Date], l.Building, u.FName + N' ' + u.LName, u.Email, u.Phone_Number
FROM Claim_request cr
JOIN Found_item_report f ON f.FRID = cr.FRID
JOIN Item i ON i.IID = f.IID
JOIN Category c ON c.CID = i.CID
JOIN Location l ON l.LID = f.LID
JOIN Student s ON s.SID = cr.SID
JOIN [User] u ON u.UID = s.UID
WHERE cr.CRID = @Id AND cr.[Status] = 'Pending';";

    public void OnGet()
    {
        using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
        conn.Open();

        using (var cmd = new SqlCommand(ListSql, conn))
        using (var r = cmd.ExecuteReader())
            while (r.Read())
                Claims.Add(new PendingClaim
                {
                    ClaimId = r.GetInt32(0),
                    Date = r.GetDateTime(1),
                    ItemName = r.GetString(2),
                    Claimant = r.GetString(3)
                });

        if (Id is null) return;
        using (var cmd = new SqlCommand(DetailSql, conn))
        {
            cmd.Parameters.AddWithValue("@Id", Id.Value);
            using var r = cmd.ExecuteReader();
            if (r.Read())
                Selected = new ClaimDetail
                {
                    ClaimId = r.GetInt32(0),
                    Date = r.GetDateTime(1),
                    Proof = r.GetString(2),
                    ItemName = r.GetString(3),
                    ItemDesc = r.IsDBNull(4) ? null : r.GetString(4),
                    CategoryName = r.GetString(5),
                    FoundDate = r.GetDateTime(6),
                    Building = r.GetString(7),
                    Claimant = r.GetString(8),
                    Email = r.GetString(9),
                    Phone = r.IsDBNull(10) ? null : r.GetString(10)
                };
        }
    }

    // Same update as Q4 in 03_ApplicationQueries.sql
    public IActionResult OnPost(int id, string decision)
    {
        if (decision != "Approved" && decision != "Rejected") return BadRequest();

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
            "UPDATE Claim_request SET [Status] = @Status, Staff_UID = @Staff WHERE CRID = @Id AND [Status] = 'Pending'", conn);
        cmd.Parameters.AddWithValue("@Status", decision);
        cmd.Parameters.AddWithValue("@Staff", staffUid);
        cmd.Parameters.AddWithValue("@Id", id);
        Message = cmd.ExecuteNonQuery() == 1 ? $"Claim {decision.ToLower()}." : "This claim was already reviewed.";
        return RedirectToPage();
    }
}