using LostandFoundWeb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LostandFoundWeb.Pages.Admin
{
    public class DashboardModel : PageModel
    {
        private readonly DbHelper _db;

        public DashboardModel(DbHelper db)
        {
            _db = db;
        }

        
        public int TotalUsers { get; set; }
        public int CatalogItems { get; set; }
        public int CompletedHandovers { get; set; }
        public int AuditLogEvents { get; set; }
        public int PendingClaims { get; set; }
        public int ClaimedItems { get; set; }
        public int UnclaimedItems { get; set; }

        public IActionResult OnGet()
        {
           
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToPage("/Account/Login");
            }

            TotalUsers = Count("SELECT COUNT(*) FROM [User]");
            CatalogItems = Count("SELECT COUNT(*) FROM Item");
            CompletedHandovers = Count("SELECT COUNT(*) FROM Handover_report");
            AuditLogEvents = Count("SELECT COUNT(*) FROM Audit_log");
            PendingClaims = Count("SELECT COUNT(*) FROM Claim_request WHERE [Status] = 'Pending'");
            ClaimedItems = Count("SELECT COUNT(*) FROM Item WHERE [Status] = 'Claimed'");
            UnclaimedItems = Count("SELECT COUNT(*) FROM Item WHERE [Status] = 'Unclaimed'");

            return Page();
        }

        
        private int Count(string sql)
        {
            object? result = _db.ExecuteScalar(sql);
            return Convert.ToInt32(result);
        }
    }
}