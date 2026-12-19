using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LostandFoundWeb.Pages.Staff;

public abstract class StaffPageModel : PageModel
{
    protected int StaffUid { get; private set; }

    protected IActionResult? RequireStaff()
    {
        int? uid = HttpContext.Session.GetInt32("UserUID");
        string? role = HttpContext.Session.GetString("UserRole");

        if (uid is null || string.IsNullOrWhiteSpace(role))
            return RedirectToPage("/Account/Login");

        if (!string.Equals(role, "Staff", StringComparison.OrdinalIgnoreCase))
            return RedirectToPage("/Index");

        StaffUid = uid.Value;
        return null;
    }
}