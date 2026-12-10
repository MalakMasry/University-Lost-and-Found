using LostandFoundWeb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LostandFoundWeb.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly DbHelper _db;

        public LoginModel(DbHelper db)
        {
            _db = db;
        }

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
            // Phase 1: Renders Login.cshtml cleanly
        }

        public IActionResult OnGetLogout()
        {
            // Phase 1 & 2: Clears session keys (UID, UserName, Role) and returns to home page
            HttpContext.Session.Clear();
            return RedirectToPage("/Index");
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Please enter both email and password.";
                return Page();
            }

            // Phase 2: Member 2 writes code here
            // 1. Query User table (joined with Student/Staff/Admin) matching Email & Password via _db.ExecuteQuery(...)
            // 2. If invalid, set ErrorMessage = "Invalid email or password." and return Page();
            // 3. Store session keys:
            //    HttpContext.Session.SetInt32("UID", uid);
            //    HttpContext.Session.SetString("UserName", fullName);
            //    HttpContext.Session.SetString("Role", role);
            // 4. Call _db.LogAudit(uid, "User logged in");
            // 5. Redirect based on Role ("Admin" -> "/Admin/Dashboard", "Staff" -> "/Staff/Dashboard", else "/Index")

            ErrorMessage = "Login database verification will be enabled in Phase 2.";
            return Page();
        }
    }
}