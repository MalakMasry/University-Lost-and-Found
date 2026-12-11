using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LostandFoundWeb.Pages.Admin
{
    public class ManageReportsModel : PageModel
    {
        public void OnGet()
        {
            // Phase 2: load Audit_log rows with the Lost, Found, Claim and Handover records that point to each ALID
        }
    }
}