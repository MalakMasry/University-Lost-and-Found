using System.Data;
using LostandFoundWeb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LostandFoundWeb.Pages.Admin
{
    public class ReportsModel : PageModel
    {
        private readonly DbHelper _db;

        public ReportsModel(DbHelper db)
        {
            _db = db;
        }

       
        public int TotalItems { get; set; }
        public int LostCount { get; set; }
        public int FoundCount { get; set; }
        public int ApprovedClaims { get; set; }
        public int DecidedClaims { get; set; }    
        public decimal ApprovalRate { get; set; }

        
        public DataTable ByCategory { get; set; } = new DataTable();
        public DataTable ByLocation { get; set; } = new DataTable();
        public DataTable HandoversPerMonth { get; set; } = new DataTable();
        public DataTable LostVsFoundByCategory { get; set; } = new DataTable();

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToPage("/Account/Login");
            }

            
            TotalItems = Convert.ToInt32(_db.ExecuteScalar("SELECT COUNT(*) FROM Item"));

          
            LostCount = Convert.ToInt32(_db.ExecuteScalar("SELECT COUNT(*) FROM Lost_item_report"));
            FoundCount = Convert.ToInt32(_db.ExecuteScalar("SELECT COUNT(*) FROM Found_item_report"));

           
            ApprovedClaims = Convert.ToInt32(_db.ExecuteScalar(
                "SELECT COUNT(*) FROM Claim_request WHERE [Status] = 'Approved'"));
            DecidedClaims = Convert.ToInt32(_db.ExecuteScalar(
                "SELECT COUNT(*) FROM Claim_request WHERE [Status] IN ('Approved', 'Rejected')"));

            if (DecidedClaims > 0)
            {
                ApprovalRate = Math.Round(100m * ApprovedClaims / DecidedClaims, 2);
            }
            else
            {
                ApprovalRate = 0;
            }

            
            ByCategory = _db.ExecuteQuery(@"
                SELECT C.Category_Name, COUNT(I.IID) AS ItemCount
                FROM Category C
                LEFT JOIN Item I ON I.CID = C.CID
                GROUP BY C.Category_Name
                ORDER BY ItemCount DESC");

           
            ByLocation = _db.ExecuteQuery(@"
                SELECT L.Building, COUNT(*) AS ReportCount
                FROM (SELECT LID FROM Lost_item_report
                      UNION ALL
                      SELECT LID FROM Found_item_report) R
                INNER JOIN Location L ON L.LID = R.LID
                GROUP BY L.Building
                ORDER BY ReportCount DESC");

            
            HandoversPerMonth = _db.ExecuteQuery(@"
                SELECT FORMAT([Date], 'yyyy-MM') AS [Month], COUNT(*) AS Handovers
                FROM Handover_report
                GROUP BY FORMAT([Date], 'yyyy-MM')
                ORDER BY [Month]");

            
            LostVsFoundByCategory = _db.ExecuteQuery(@"
                SELECT C.Category_Name,
                       (SELECT COUNT(*) FROM Lost_item_report LR
                        INNER JOIN Item I1 ON LR.IID = I1.IID
                        WHERE I1.CID = C.CID) AS LostCount,
                       (SELECT COUNT(*) FROM Found_item_report FR
                        INNER JOIN Item I2 ON FR.IID = I2.IID
                        WHERE I2.CID = C.CID) AS FoundCount
                FROM Category C
                ORDER BY C.Category_Name");

            return Page();
        }
    }
}