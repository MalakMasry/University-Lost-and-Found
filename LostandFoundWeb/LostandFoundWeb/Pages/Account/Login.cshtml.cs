using LostandFoundWeb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Security.Cryptography;

public class LoginModel : PageModel
{
    private readonly DbHelper _db;

    public LoginModel(DbHelper db)
    {
        _db = db;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public class InputModel
    {
        [Required(ErrorMessage = "Enter your email")]
        [EmailAddress(ErrorMessage = "Enter a valid email")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Enter your password")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";
    }

    public IActionResult OnGet()
    {
        string? UserRole = HttpContext.Session.GetString("UserRole");
        if (!string.IsNullOrWhiteSpace(UserRole))
        {
            return RedirectByRole(UserRole);
        }
        return Page();
    }

    public IActionResult OnPost()
    {

        if (!ModelState.IsValid)
        {
            return Page();
        }

        string query = @"
        SELECT U.UID, U.FName, U.LName, U.Email, U.[Password],
               CASE
                   WHEN A.UID  IS NOT NULL THEN 'Admin'
                   WHEN SF.UID IS NOT NULL THEN 'Staff'
                   WHEN ST.UID IS NOT NULL THEN 'Student'
               END AS Role,
               ST.SID
        FROM [User] U
        LEFT JOIN Admin   A  ON A.UID  = U.UID
        LEFT JOIN Staff   SF ON SF.UID = U.UID
        LEFT JOIN Student ST ON ST.UID = U.UID
        WHERE U.Email = @Email;";

        SqlParameter[] parameters =
        {
            new SqlParameter("@Email", Input.Email.Trim())
        };

        DataTable result = _db.ExecuteQuery(query, parameters);

        if (result.Rows.Count == 0)
        {
            ErrorMessage = "Invalid email or password.";
            return Page();
        }
        
        DataRow row = result.Rows[0];
        string storedHash = row["Password"]?.ToString() ?? "";
        if (!PasswordHelper.VerifyPassword(Input.Password, storedHash))
        {
            ErrorMessage = "Invalid email or password.";
            return Page();
        }

        string role = row["Role"]?.ToString() ?? "";
        if (string.IsNullOrWhiteSpace(role))
        {
            ErrorMessage = "Your account does not have an assigned role. Contact an administrator.";
            return Page();
        }

        int UID = Convert.ToInt32(row["UID"]);
        string fullName = $"{row["FName"]} {row["LName"]}".Trim();
        HttpContext.Session.SetInt32("UserUID", UID);
        HttpContext.Session.SetString("UserName", fullName);
        HttpContext.Session.SetString("UserRole", role);
        if (role == "Student" && row["SID"] != DBNull.Value)
        {
            HttpContext.Session.SetInt32("StudentSID", Convert.ToInt32(row["SID"]));
        }

        return RedirectByRole(role);
    }

    private IActionResult RedirectByRole(string role)
    {
        if(role == "Admin")
        {
            return RedirectToPage("/Admin/Dashboard");
        }
        else if(role == "Staff")
        {
            return RedirectToPage("/Staff/Dashboard");
        }
        else if (role == "Student")
        {
            return RedirectToPage("/Index");
        }
        return RedirectToPage("/Browse");
    }
}