using LostandFoundWeb.Data;
using LostandFoundWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LostandFoundWeb.Pages.Admin
{
    public class ManageUsersModel : PageModel
    {
        private readonly DbHelper _db;

        public ManageUsersModel(DbHelper db)
        {
            _db = db;
        }

        // PHASE 1 TODO (Member 1 / Member 2):
        // Declare the public properties that the HTML page needs to display or bind:
        // - A list of UserAccount objects to populate the users table
        // - A [BindProperty] string for searching/filtering users
        // - Properties for StatusMessage / ErrorMessage alerts

        public void OnGet()
        {
            // PHASE 1 TODO (Member 1):
            // Populate the users list with hardcoded sample UserAccount objects so the UI table renders in Phase 1.

            // PHASE 2 TODO (Member 2):
            // Replace dummy data with a SQL SELECT joining [User] with Student, Staff, and Admin (filtered by search term if provided).
        }

        public IActionResult OnPostUpdateRole(int uid, string newRole)
        {
            // PHASE 2 TODO (Member 2):
            // Execute a SQL transaction to move the user's record between Student, Staff, and Admin subtype tables, then redirect to Page().
            throw new NotImplementedException();
        }

        public IActionResult OnPostDelete(int uid)
        {
            // PHASE 2 TODO (Member 2):
            // Execute a SQL DELETE on [User] for the given uid (or handle cascading constraints), set a status message, and redirect to Page().
            throw new NotImplementedException();
        }
    }
}