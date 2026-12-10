using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LostandFoundWeb.Pages.Admin
{
    public class ManageLocationsModel : PageModel
    {
        public void OnGet()
        {
            // Phase 2: load all rows from Location
        }

        public void OnPostAdd()
        {
            // Phase 2: insert a new Location, then log it in Audit_log
        }

        public void OnPostEdit()
        {
            // Phase 2: update an existing Location, then log it in Audit_log
        }

        public void OnPostDelete()
        {
            // Phase 2: delete a Location, then log it in Audit_log
        }
    }
}