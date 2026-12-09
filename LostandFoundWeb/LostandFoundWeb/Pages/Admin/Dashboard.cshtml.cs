// ============================================================================
// OWNER: Member 1 (Role Dashboards - Admin Home)
// TABLES: User, Student, Staff, Admin, Item, Handover_Report, Audit_Log
// TASKS:
//   1. Fetch high-level system counts across users, items, handovers, and audit logs.
// ============================================================================
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LostandFoundWeb.Pages.Admin
{
    public class DashboardModel : PageModel
    {
        public void OnGet()
        {
            // TODO (Member 1): Load admin overview metrics
        }
    }
}