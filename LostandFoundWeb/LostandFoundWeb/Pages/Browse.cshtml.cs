using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LostandFoundWeb.Pages;
public class BrowseModel : PageModel
{
    public IActionResult OnGet() => RedirectToPage("/Index");
}