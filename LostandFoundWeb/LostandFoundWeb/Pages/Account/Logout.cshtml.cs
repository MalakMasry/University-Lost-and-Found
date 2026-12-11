using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LostandFoundWeb.Pages.Account
{
    public class LogoutModel : PageModel
    {
        public void OnGet()
        {
            // PHASE 1: GUI only, nothing to clear yet.
            // PHASE 2: sign the user out here (for example HttpContext.SignOutAsync)
            // before the page renders.
        }
    }
}
