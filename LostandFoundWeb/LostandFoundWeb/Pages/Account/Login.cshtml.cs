// ============================================================================
// OWNER: Member 1 (Accounts & Authentication)
// TABLES: User, Student, Staff, Admin
// TASKS:
//   1. OnPost: Verify email + hashed password in [User].
//   2. Detect user role by checking [Student], [Staff], and [Admin] tables.
//   3. Set ErrorMessage if invalid; otherwise redirect to Student/Staff/Admin Home.
// ============================================================================
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LostandFoundWeb.Pages.Account
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
            // TODO (Member 1): Initialize login page
        }

        public IActionResult OnPost()
        {
            // TODO (Member 1 - Phase 2): Authenticate user & detect role from DB
            return Page();
        }
    }
}