using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LostandFoundWeb.Pages.Admin
{
    public class ManageCatalogModel : PageModel
    {
        public void OnGet()
        {
            // Phase 2: load the categories list
        }

        public IActionResult OnPostAdd()
        {
            // Phase 2: add a category
            return Page();
        }

        public IActionResult OnPostEdit()
        {
            // Phase 2: edit a category
            return Page();
        }

        public IActionResult OnPostDelete()
        {
            // Phase 2: delete a category
            return Page();
        }
    }
}