using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LostandFoundWeb.Pages;

// The navigation bar links to /Browse, but the browse page is Index.
// This page only sends the visitor to the right place.
public class BrowseModel : PageModel
{
    public IActionResult OnGet() => RedirectToPage("/Index");
}
