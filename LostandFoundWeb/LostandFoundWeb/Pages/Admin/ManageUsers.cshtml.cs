// ============================================================================
// OWNER: Member 1 (Manage Accounts & Create Admin)
// TABLES: User, Student, Staff, Admin
// TASKS:
//   1. OnGet: Load users joined with Student/Staff/Admin filtered by RoleFilter & SearchTerm.
//   2. OnPostCreateUser: Transaction INSERT into [User] + [Student]/[Staff]/[Admin]
//      (supports Admin creating another Admin with Admin_Level).
//   3. OnPostUpdateUser: UPDATE user info & role-specific attribute.
//   4. OnPostDeleteUser: DELETE user account (cascade/clean subtype row).
// ============================================================================
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LostandFoundWeb.Pages.Admin
{
    public class ManageUsersModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string? RoleFilter { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        public void OnGet()
        {
            // TODO (Member 1): Query [User] LEFT JOIN [Student]/[Staff]/[Admin] with filters
        }

        public IActionResult OnPostCreateUser()
        {
            // TODO (Member 1 - Phase 2): Hash password & INSERT into [User] + subtype in transaction
            return RedirectToPage();
        }

        public IActionResult OnPostUpdateUser(int uid)
        {
            // TODO (Member 1 - Phase 2): UPDATE [User] and subtype record
            return RedirectToPage();
        }

        public IActionResult OnPostDeleteUser(int uid)
        {
            // TODO (Member 1 - Phase 2): DELETE user account
            return RedirectToPage();
        }
    }
}