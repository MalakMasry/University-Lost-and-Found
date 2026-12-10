using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LostandFoundWeb.Pages.Admin
{
    public class ManageAccountsModel : PageModel
    {
        public void OnGet()
        {
            // Phase 2: load students and staff (User joined with Student / Staff)
        }

        public void OnPostAdd()
        {
            // Phase 2: insert into User, then into Student or Staff with the same UID
        }

        public void OnPostEdit()
        {
            // Phase 2: update User and the Student / Staff row
        }

        public void OnPostDelete()
        {
            // Phase 2: delete the Student / Staff row, then the User row
        }
    }
}