using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

// Keep the namespace line Visual Studio generated for your project, if it has one.

public class ChangePasswordModel : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? SuccessMessage { get; set; }
    public string? ErrorMessage { get; set; }

    public class InputModel
    {
        [Required(ErrorMessage = "Enter your current password")]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; } = "";

        [Required(ErrorMessage = "Enter a new password")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Use at least 8 characters")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = "";

        [Required(ErrorMessage = "Confirm your new password")]
        [DataType(DataType.Password)]
        [Compare(nameof(NewPassword), ErrorMessage = "The passwords don't match")]
        public string ConfirmPassword { get; set; } = "";
    }

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // Phase 2: check the current password against [User].[Password] for the
        // logged-in user, then update it with the new (hashed) password.
        // For now the page only shows the success state.
        SuccessMessage = "Password updated.";
        ModelState.Clear();
        Input = new InputModel();
        return Page();
    }
}
