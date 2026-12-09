// ============================================================================
// OWNER: Member 1 (Accounts & Authentication)
// TABLES: User
// TASKS:
//   1. Verify OldPassword matches current user's hashed password in [User].
//   2. Ensure NewPassword == ConfirmNewPassword, hash it, and UPDATE [User].
// ============================================================================
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LostandFoundWeb.Pages.Account
{
    public class ChangePasswordModel : PageModel
    {
        [BindProperty] public string OldPassword { get; set; } = string.Empty;
        [BindProperty] public string NewPassword { get; set; } = string.Empty;
        [BindProperty] public string ConfirmNewPassword { get; set; } = string.Empty;

        public void OnGet()
        {
            // TODO (Member 1): Initialize change password view
        }

        public IActionResult OnPost()
        {
            // TODO (Member 1 - Phase 2): Verify old hash & UPDATE [User] password hash
            return Page();
        }
    }
}