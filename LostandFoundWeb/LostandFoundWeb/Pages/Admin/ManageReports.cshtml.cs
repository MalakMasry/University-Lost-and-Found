using System.Data;
using LostandFoundWeb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LostandFoundWeb.Pages.Admin
{
    public class ManageReportsModel : PageModel
    {
        private readonly DbHelper _db;

        public ManageReportsModel(DbHelper db)
        {
            _db = db;
        }

        
        public DataTable Reports { get; set; } = new DataTable();

       
        public DataTable Categories { get; set; } = new DataTable();
        public DataTable Locations { get; set; } = new DataTable();

        [TempData]
        public string? Message { get; set; }

       
        [BindProperty]
        public string ReportType { get; set; } = "";     

        [BindProperty]
        public string ItemName { get; set; } = "";

        [BindProperty]
        public int CategoryId { get; set; }

        [BindProperty]
        public int LocationId { get; set; }

        [BindProperty]
        public DateTime ReportDate { get; set; } = DateTime.Today;

        [BindProperty]
        public TimeSpan ReportTime { get; set; }

        [BindProperty]
        public string? Description { get; set; }

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToPage("/Account/Login");
            }

            LoadData();
            return Page();
        }

       
        public IActionResult OnPostAdd()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToPage("/Account/Login");
            }

         
            if (ReportType != "Lost" && ReportType != "Found")
            {
                Message = "Please select the report type.";
                return RedirectToPage();
            }
            if (string.IsNullOrWhiteSpace(ItemName) || CategoryId == 0 || LocationId == 0)
            {
                Message = "Item name, category and location are required.";
                return RedirectToPage();
            }

            int? adminUid = HttpContext.Session.GetInt32("UserUID");

            
            object? newItemId = _db.ExecuteScalar(
                @"INSERT INTO Item (Item_Name, Item_Desc, CID)
                  VALUES (@name, @desc, @cid);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);",
                new SqlParameter[]
                {
                    new SqlParameter("@name", ItemName.Trim()),
                    new SqlParameter("@desc", (object?)Description ?? DBNull.Value),
                    new SqlParameter("@cid", CategoryId)
                });
            int itemId = Convert.ToInt32(newItemId);

           
            object? newAuditId = _db.ExecuteScalar(
                "INSERT INTO Audit_log DEFAULT VALUES; SELECT CAST(SCOPE_IDENTITY() AS INT);");
            int auditId = Convert.ToInt32(newAuditId);

            
            string table = ReportType == "Lost" ? "Lost_item_report" : "Found_item_report";

            string sql = "INSERT INTO " + table +
                         " ([Time], [Date], [Status], Description, Admin_UID, LID, ALID, IID) " +
                         "VALUES (@time, @date, 'Approved', @desc, @admin, @lid, @alid, @iid)";

            _db.ExecuteNonQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@time", ReportTime),
                new SqlParameter("@date", ReportDate.Date),
                new SqlParameter("@desc", (object?)Description ?? DBNull.Value),
                new SqlParameter("@admin", (object?)adminUid ?? DBNull.Value),
                new SqlParameter("@lid", LocationId),
                new SqlParameter("@alid", auditId),
                new SqlParameter("@iid", itemId)
            });

            Message = "Report added.";
            return RedirectToPage();
        }

       
        public IActionResult OnPostDelete(string type, int id)
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToPage("/Account/Login");
            }

            if (type != "Lost" && type != "Found")
            {
                return RedirectToPage();
            }

            
            string table = type == "Lost" ? "Lost_item_report" : "Found_item_report";
            string idColumn = type == "Lost" ? "LRID" : "FRID";

            try
            {
              
                object? itemId = _db.ExecuteScalar(
                    "SELECT IID FROM " + table + " WHERE " + idColumn + " = @id",
                    new SqlParameter[] { new SqlParameter("@id", id) });

                
                _db.ExecuteNonQuery(
                    "DELETE FROM " + table + " WHERE " + idColumn + " = @id",
                    new SqlParameter[] { new SqlParameter("@id", id) });

               
                if (itemId != null)
                {
                    _db.ExecuteNonQuery(
                        "DELETE FROM Item WHERE IID = @iid",
                        new SqlParameter[] { new SqlParameter("@iid", Convert.ToInt32(itemId)) });
                }

                Message = "Report deleted.";
            }
            catch (SqlException)
            {
                
                Message = "Cannot delete this report because it is linked to other records (e.g. a claim).";
            }

            return RedirectToPage();
        }

        private void LoadData()
        {
            Reports = _db.ExecuteQuery(@"
                SELECT 'Lost' AS ReportType, R.LRID AS ReportId, I.Item_Name,
                       L.Building, R.[Date], R.[Status]
                FROM Lost_item_report R
                INNER JOIN Item I ON R.IID = I.IID
                INNER JOIN Location L ON R.LID = L.LID
                UNION ALL
                SELECT 'Found', F.FRID, I.Item_Name,
                       L.Building, F.[Date], F.[Status]
                FROM Found_item_report F
                INNER JOIN Item I ON F.IID = I.IID
                INNER JOIN Location L ON F.LID = L.LID
                ORDER BY [Date] DESC");

            Categories = _db.ExecuteQuery(
                "SELECT CID, Category_Name FROM Category ORDER BY Category_Name");

            Locations = _db.ExecuteQuery(
                "SELECT LID, Building, [Floor], Zone, Room_number FROM Location ORDER BY Building, [Floor], Zone");
        }
    }
}