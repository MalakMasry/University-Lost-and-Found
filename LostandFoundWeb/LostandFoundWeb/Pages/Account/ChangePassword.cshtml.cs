using System.ComponentModel.DataAnnotations;
using System.Data;
using LostandFoundWeb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

public class ChangePasswordModel : PageModel
{
    private readonly DbHelper _db;

    public ChangePasswordModel(DbHelper db)
    {
        _db = db;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ErrorMessage { get; set; }
    public string? SuccessMessage { get; set; }

    public class InputModel
    {
        [Required(ErrorMessage = "Enter your current password")]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; } = "";

        [Required(ErrorMessage = "Enter a new password")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = "";

        [Required(ErrorMessage = "Confirm your new password")]
        [Compare(nameof(NewPassword), ErrorMessage = "New password and confirmation do not match")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = "";
    }

    public IActionResult OnGet()
    {
        int? uid = HttpContext.Session.GetInt32("UserUID");
        if (uid == null)
        {
            return RedirectToPage("/Account/Login");
        }

        return Page();
    }

    public IActionResult OnPost()
    {
        int? uid = HttpContext.Session.GetInt32("UserUID");
        if (uid == null)
        {
            return RedirectToPage("/Account/Login");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        string query = "SELECT [Password] FROM [User] WHERE UID = @UID;";
        SqlParameter[] parameters =
        {
            new SqlParameter("@UID", uid.Value)
        };

        DataTable result = _db.ExecuteQuery(query, parameters);

        if (result.Rows.Count == 0)
        {
            ErrorMessage = "Account not found.";
            return Page();
        }

        DataRow row = result.Rows[0];
        string storedHash = row["Password"]?.ToString() ?? "";
        if (!PasswordHelper.VerifyPassword(Input.CurrentPassword, storedHash))
        {
            ModelState.AddModelError("Input.CurrentPassword", "Current password is incorrect.");
            return Page();
        }

        string newHash = PasswordHelper.HashPassword(Input.NewPassword);
        string updateQuery = "UPDATE [User] SET [Password] = @NewPassword WHERE UID = @UID;";
        SqlParameter[] updateParameters =
        {
            new SqlParameter("@NewPassword", newHash),
            new SqlParameter("@UID", uid.Value)
        };
        _db.ExecuteNonQuery(updateQuery, updateParameters);

        SuccessMessage = "Your password has been updated.";
        ModelState.Clear();
        Input = new InputModel();
        return Page();
    }
}