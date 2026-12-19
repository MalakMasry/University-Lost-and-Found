using System.ComponentModel.DataAnnotations;
using System.Data;
using LostandFoundWeb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LostandFoundWeb.Pages.Student
{
    public class ReportItemModel : PageModel
    {
        private readonly DbHelper _db;
        public ReportItemModel(DbHelper db) => _db = db;

        [BindProperty]
        public string ReportType { get; set; } = "Lost";   // "Lost" or "Found"

        [BindProperty]
        [Required(ErrorMessage = "Enter the item name")]
        [StringLength(100, ErrorMessage = "Item name can be at most 100 characters")]
        public string ItemName { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Choose a category")]
        public int? CategoryId { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Choose a location")]
        public int? LocationId { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Enter the date")]
        public DateTime? Date { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Enter the time")]
        public TimeSpan? Time { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Enter a description")]
        [StringLength(500, ErrorMessage = "Description can be at most 500 characters")]
        public string Description { get; set; } = "";

        public List<Option> Categories { get; } = new();
        public List<Option> Locations { get; } = new();
        public string? ErrorMessage { get; set; }

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetInt32("UserUID") == null) return RedirectToPage("/Account/Login");
            if (HttpContext.Session.GetInt32("StudentSID") == null) return RedirectToPage("/Index");

            LoadDropdowns();
            return Page();
        }

        public IActionResult OnPost()
        {
            if (HttpContext.Session.GetInt32("UserUID") == null) return RedirectToPage("/Account/Login");
            int? sid = HttpContext.Session.GetInt32("StudentSID");
            if (sid == null) return RedirectToPage("/Index");

            LoadDropdowns();

            // Checks that the [Required] and [StringLength] attributes cannot do
            if (ReportType != "Lost" && ReportType != "Found")
                ModelState.AddModelError(nameof(ReportType), "Choose lost or found");
            if (CategoryId != null && !Categories.Any(c => c.Id == CategoryId))
                ModelState.AddModelError(nameof(CategoryId), "Choose a category from the list");
            if (LocationId != null && !Locations.Any(l => l.Id == LocationId))
                ModelState.AddModelError(nameof(LocationId), "Choose a location from the list");
            if (Time != null && (Time < TimeSpan.Zero || Time >= TimeSpan.FromDays(1)))
                ModelState.AddModelError(nameof(Time), "Enter a valid time");
            else if (Date != null && Time != null && Date.Value.Date + Time.Value > DateTime.Now)
                ModelState.AddModelError(nameof(Date), "The date and time cannot be in the future");
            if (Date != null && Date.Value.Year < 2000)
                ModelState.AddModelError(nameof(Date), "Enter a valid date");

            if (!ModelState.IsValid) return Page();

            // Only these two table names are ever put into the SQL text.
            string table = ReportType == "Lost" ? "Lost_item_report" : "Found_item_report";

            // Audit_log, Item and the report are saved together: all three or none.
            using SqlConnection conn = _db.GetConnection();
            conn.Open();
            using SqlTransaction tx = conn.BeginTransaction();
            try
            {
                int alid;
                using (var cmd = new SqlCommand("INSERT INTO Audit_log OUTPUT INSERTED.ALID DEFAULT VALUES;", conn, tx))
                    alid = Convert.ToInt32(cmd.ExecuteScalar());

                int iid;
                using (var cmd = new SqlCommand(@"
INSERT INTO Item (Item_Name, Item_Desc, CID)
OUTPUT INSERTED.IID
VALUES (@Name, @Desc, @CID);", conn, tx))
                {
                    cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = ItemName.Trim();
                    cmd.Parameters.Add("@Desc", SqlDbType.NVarChar, 500).Value = Description.Trim();
                    cmd.Parameters.Add("@CID", SqlDbType.Int).Value = CategoryId!.Value;
                    iid = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // [Status] is not listed, so the database sets its default: 'Pending'
                using (var cmd = new SqlCommand($@"
INSERT INTO {table} ([Time], [Date], Description, SID, LID, ALID, IID)
VALUES (@Time, @Date, @Desc, @SID, @LID, @ALID, @IID);", conn, tx))
                {
                    cmd.Parameters.Add("@Time", SqlDbType.Time).Value = Time!.Value;
                    cmd.Parameters.Add("@Date", SqlDbType.Date).Value = Date!.Value.Date;
                    cmd.Parameters.Add("@Desc", SqlDbType.NVarChar, 500).Value = Description.Trim();
                    cmd.Parameters.Add("@SID", SqlDbType.Int).Value = sid.Value;
                    cmd.Parameters.Add("@LID", SqlDbType.Int).Value = LocationId!.Value;
                    cmd.Parameters.Add("@ALID", SqlDbType.Int).Value = alid;
                    cmd.Parameters.Add("@IID", SqlDbType.Int).Value = iid;
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
            }
            catch (SqlException)
            {
                tx.Rollback();
                ErrorMessage = "Could not save your report. Please try again.";
                return Page();
            }

            TempData["SuccessMessage"] = $"Your {ReportType.ToLower()} report was submitted. Staff will review it.";
            return RedirectToPage("/Student/Dashboard");
        }

        private void LoadDropdowns()
        {
            DataTable categories = _db.ExecuteQuery("SELECT CID, Category_Name FROM Category ORDER BY Category_Name;");
            foreach (DataRow row in categories.Rows)
                Categories.Add(new Option((int)row["CID"], (string)row["Category_Name"]));

            DataTable locations = _db.ExecuteQuery(@"
SELECT l.LID,
       l.Building + ISNULL(N' - Floor ' + l.[Floor], N'') + ISNULL(N' - Zone ' + l.Zone, N'') + ISNULL(N' - Room ' + l.Room_number, N'') AS LocationText
FROM Location l
ORDER BY l.Building, l.[Floor], l.Zone, l.Room_number;");
            foreach (DataRow row in locations.Rows)
                Locations.Add(new Option((int)row["LID"], (string)row["LocationText"]));
        }
    }
}
