using System.ComponentModel.DataAnnotations;
using System.Data;
using LostandFoundWeb.Data;
using LostandFoundWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LostandFoundWeb.Pages.Student
{
    public class SubmitClaimModel : PageModel
    {
        private readonly DbHelper _db;
        public SubmitClaimModel(DbHelper db) => _db = db;

        // Comes from the link on ItemDetails (?foundId=5) or from the dropdown
        [BindProperty(SupportsGet = true)]
        [Required(ErrorMessage = "Choose an item")]
        public int? FoundId { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Enter your proof of ownership")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Proof must be between 10 and 500 characters")]
        public string Proof { get; set; } = "";

        public List<ItemReport> FoundItems { get; } = new();
        public ItemReport? Selected { get; set; }
        public string? ErrorMessage { get; set; }

        // A student can claim a found item when: the report is approved, the item is unclaimed,
        // nobody's claim was approved, the student did not report it, and has no pending claim on it.
        private const string ClaimableRules = @"
      f.[Status] = 'Approved'
  AND i.[Status] = 'Unclaimed'
  AND (f.SID IS NULL OR f.SID <> @SID)
  AND NOT EXISTS (SELECT 1 FROM Claim_request cr
                  WHERE cr.FRID = f.FRID
                    AND (cr.[Status] = 'Approved' OR (cr.[Status] = 'Pending' AND cr.SID = @SID)))";

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetInt32("UserUID") == null) return RedirectToPage("/Account/Login");
            int? sid = HttpContext.Session.GetInt32("StudentSID");
            if (sid == null) return RedirectToPage("/Index");

            ModelState.Clear();   // do not show "required" errors before the form is submitted
            LoadFoundItems(sid.Value);
            if (FoundId != null && Selected == null)
                ErrorMessage = "This item cannot be claimed. Choose another item from the list.";
            return Page();
        }

        public IActionResult OnPost()
        {
            if (HttpContext.Session.GetInt32("UserUID") == null) return RedirectToPage("/Account/Login");
            int? sid = HttpContext.Session.GetInt32("StudentSID");
            if (sid == null) return RedirectToPage("/Index");

            LoadFoundItems(sid.Value);
            if (FoundId != null && Selected == null)
                ModelState.AddModelError(nameof(FoundId), "This item cannot be claimed. Choose another item.");
            if (!ModelState.IsValid) return Page();

            // Audit_log and Claim_request are saved together: both or none.
            using SqlConnection conn = _db.GetConnection();
            conn.Open();
            using SqlTransaction tx = conn.BeginTransaction();
            try
            {
                int alid;
                using (var cmd = new SqlCommand("INSERT INTO Audit_log OUTPUT INSERTED.ALID DEFAULT VALUES;", conn, tx))
                    alid = Convert.ToInt32(cmd.ExecuteScalar());

                // The rules are checked again here, in case the item was claimed a moment ago.
                int saved;
                using (var cmd = new SqlCommand($@"
INSERT INTO Claim_request ([Time], [Date], [Status], Proof, SID, ALID, FRID)
SELECT CAST(GETDATE() AS TIME(0)), CAST(GETDATE() AS DATE), 'Pending', @Proof, @SID, @ALID, f.FRID
FROM Found_item_report f
JOIN Item i ON i.IID = f.IID
WHERE f.FRID = @FRID AND {ClaimableRules};", conn, tx))
                {
                    cmd.Parameters.Add("@Proof", SqlDbType.NVarChar, 500).Value = Proof.Trim();
                    cmd.Parameters.Add("@SID", SqlDbType.Int).Value = sid.Value;
                    cmd.Parameters.Add("@ALID", SqlDbType.Int).Value = alid;
                    cmd.Parameters.Add("@FRID", SqlDbType.Int).Value = FoundId!.Value;
                    saved = cmd.ExecuteNonQuery();
                }

                if (saved == 0)
                {
                    tx.Rollback();
                    ErrorMessage = "This item can no longer be claimed.";
                    return Page();
                }
                tx.Commit();
            }
            catch (SqlException)
            {
                tx.Rollback();
                ErrorMessage = "Could not save your claim. Please try again.";
                return Page();
            }

            TempData["SuccessMessage"] = "Your claim was submitted. Staff will review your proof.";
            return RedirectToPage("/Student/MyClaims");
        }

        private void LoadFoundItems(int sid)
        {
            string sql = $@"
SELECT f.FRID, f.[Date] AS FoundDate, i.Item_Name, c.Category_Name,
       l.Building + ISNULL(N' - Floor ' + l.[Floor], N'') + ISNULL(N' - Zone ' + l.Zone, N'') + ISNULL(N' - Room ' + l.Room_number, N'') AS LocationText
FROM Found_item_report f
JOIN Item i     ON i.IID = f.IID
JOIN Category c ON c.CID = i.CID
JOIN Location l ON l.LID = f.LID
WHERE {ClaimableRules}
ORDER BY i.Item_Name, f.[Date] DESC;";

            SqlParameter[] parameters = { new SqlParameter("@SID", SqlDbType.Int) { Value = sid } };
            foreach (DataRow row in _db.ExecuteQuery(sql, parameters).Rows)
            {
                FoundItems.Add(new ItemReport
                {
                    ReportID = (int)row["FRID"],
                    ReportType = "Found",
                    Date = (DateTime)row["FoundDate"],
                    ItemName = (string)row["Item_Name"],
                    CategoryName = (string)row["Category_Name"],
                    LocationDisplay = (string)row["LocationText"]
                });
            }
            Selected = FoundItems.FirstOrDefault(x => x.ReportID == FoundId);
        }
    }
}
