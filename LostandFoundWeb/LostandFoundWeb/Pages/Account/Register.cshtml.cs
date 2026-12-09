// ============================================================================
// OWNER: Member 1 (Accounts & Authentication)
// TABLES: User, Student, Staff
// TASKS:
//   1. Validate form fields & confirm password match.
//   2. Hash password before storing in [User].Password (VARCHAR 255).
//   3. Execute single transaction: INSERT into [User], then INSERT into [Student]
//      (with Major) or [Staff] (with Department).
// ============================================================================
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LostandFoundWeb.Pages.Account
{
    public class RegisterModel : PageModel
    {
        [BindProperty] public string FirstName { get; set; } = string.Empty;
        [BindProperty] public string LastName { get; set; } = string.Empty;
        [BindProperty] public string Email { get; set; } = string.Empty;
        [BindProperty] public string Phone { get; set; } = string.Empty;
        [BindProperty] public string AccountType { get; set; } = "Student";
        [BindProperty] public string MajorOrDepartment { get; set; } = string.Empty;
        [BindProperty] public string Password { get; set; } = string.Empty;
        [BindProperty] public string ConfirmPassword { get; set; } = string.Empty;

        public void OnGet()
        {
            // TODO (Member 1): Initialize registration form
        }

        public IActionResult OnPost()
        {
            // TODO (Member 1 - Phase 2): Transaction INSERT into [User] + [Student]/[Staff]
            return Page();
        }
    }
}