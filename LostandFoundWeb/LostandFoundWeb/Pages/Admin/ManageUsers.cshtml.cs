
using System.ComponentModel.DataAnnotations;
using System.Data;
using LostandFoundWeb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
 
namespace LostandFoundWeb.Pages.Admin
{
    public class ManageUsersModel : PageModel
    {
        private readonly DbHelper _db;
 
        public ManageUsersModel(DbHelper db)
        {
            _db = db;
        }
 
        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }
 
        [BindProperty(SupportsGet = true)]
        public string? RoleFilter { get; set; }
 
        
        [BindProperty]
        public NewAccountInput Input { get; set; } = new();
 
      
        public List<UserRow> Users { get; set; } = new();
 
     
        public Dictionary<string, string[]> DetailOptions { get; } = new()
        {
            ["student"] = new[] { "DSAI", "SWD", "IT", "BMS", "NANENG", "ENV", "CIE", "REE" },
            ["staff"] = new[] { "Security Office", "Student Affairs", "IT Services", "Library", "Facilities", "Registrar" },
            ["admin"] = new[] { "Super Admin", "Admin", "Moderator" }
        };
 
        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToPage("/Account/Login");
            }
 
            LoadUsers();
            return Page();
        }

        public IActionResult OnPostCreateUser()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToPage("/Account/Login");
            }
 
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill in all fields correctly.";
                return RedirectToPage();
            }
 
            if (Input.Role != "Student" && Input.Role != "Staff" && Input.Role != "Admin")
            {
                TempData["ErrorMessage"] = "Invalid role.";
                return RedirectToPage();
            }
 
            if (Input.Role == "Student" && Input.StudentId == null)
            {
                TempData["ErrorMessage"] = "Student ID is required for students.";
                return RedirectToPage();
            }
 
       
            int emailCount = Convert.ToInt32(_db.ExecuteScalar(
                "SELECT COUNT(*) FROM [User] WHERE Email = @email",
                new SqlParameter[] { new SqlParameter("@email", Input.Email.Trim()) }));
            if (emailCount > 0)
            {
                TempData["ErrorMessage"] = "This email is already used.";
                return RedirectToPage();
            }
 
         
            if (Input.Role == "Student")
            {
                int sidCount = Convert.ToInt32(_db.ExecuteScalar(
                    "SELECT COUNT(*) FROM Student WHERE SID = @sid",
                    new SqlParameter[] { new SqlParameter("@sid", Input.StudentId!.Value) }));
                if (sidCount > 0)
                {
                    TempData["ErrorMessage"] = "This Student ID already exists.";
                    return RedirectToPage();
                }
            }
 
            int newUid = 0;
            try
            {
                
                object? result = _db.ExecuteScalar(
                    @"INSERT INTO [User] (Email, [Password], FName, LName, Phone_Number)
                      VALUES (@email, CONVERT(NVARCHAR(255), HASHBYTES('SHA2_256', @pw), 2), @f, @l, @phone);
                      SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    new SqlParameter[]
                    {
                        new SqlParameter("@email", Input.Email.Trim()),
                        new SqlParameter("@pw", Input.Password),
                        new SqlParameter("@f", Input.FirstName.Trim()),
                        new SqlParameter("@l", Input.LastName.Trim()),
                        new SqlParameter("@phone", Input.Phone.Trim())
                    });
                newUid = Convert.ToInt32(result);
 
                
                if (Input.Role == "Student")
                {
                    _db.ExecuteNonQuery(
                        "INSERT INTO Student (SID, Major, UID) VALUES (@sid, @detail, @uid)",
                        new SqlParameter[]
                        {
                            new SqlParameter("@sid", Input.StudentId!.Value),
                            new SqlParameter("@detail", Input.RoleDetail),
                            new SqlParameter("@uid", newUid)
                        });
                }
                else if (Input.Role == "Staff")
                {
                    _db.ExecuteNonQuery(
                        "INSERT INTO Staff (UID, Department) VALUES (@uid, @detail)",
                        new SqlParameter[]
                        {
                            new SqlParameter("@uid", newUid),
                            new SqlParameter("@detail", Input.RoleDetail)
                        });
                }
                else
                {
                    _db.ExecuteNonQuery(
                        "INSERT INTO Admin (UID, Admin_Level) VALUES (@uid, @detail)",
                        new SqlParameter[]
                        {
                            new SqlParameter("@uid", newUid),
                            new SqlParameter("@detail", Input.RoleDetail)
                        });
                }
 
                TempData["SuccessMessage"] = "Account created.";
            }
            catch (SqlException)
            {
                
                if (newUid != 0)
                {
                    _db.ExecuteNonQuery(
                        "DELETE FROM [User] WHERE UID = @uid",
                        new SqlParameter[] { new SqlParameter("@uid", newUid) });
                }
                TempData["ErrorMessage"] = "Could not create the account.";
            }
 
            return RedirectToPage();
        }
 
       
        public IActionResult OnPostEdit(int uid, string firstName, string lastName, string phone, string role, string detail)
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToPage("/Account/Login");
            }
 
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                TempData["ErrorMessage"] = "First and last name are required.";
                return RedirectToPage();
            }
 
            _db.ExecuteNonQuery(
                "UPDATE [User] SET FName = @f, LName = @l, Phone_Number = @phone WHERE UID = @uid",
                new SqlParameter[]
                {
                    new SqlParameter("@f", firstName.Trim()),
                    new SqlParameter("@l", lastName.Trim()),
                    new SqlParameter("@phone", (object?)phone ?? DBNull.Value),
                    new SqlParameter("@uid", uid)
                });
 
            string? sql = null;
            if (role == "Student") sql = "UPDATE Student SET Major = @detail WHERE UID = @uid";
            else if (role == "Staff") sql = "UPDATE Staff SET Department = @detail WHERE UID = @uid";
            else if (role == "Admin") sql = "UPDATE Admin SET Admin_Level = @detail WHERE UID = @uid";
 
            if (sql != null && !string.IsNullOrWhiteSpace(detail))
            {
                _db.ExecuteNonQuery(sql, new SqlParameter[]
                {
                    new SqlParameter("@detail", detail),
                    new SqlParameter("@uid", uid)
                });
            }
 
            TempData["SuccessMessage"] = "Account updated.";
            return RedirectToPage();
        }
 
     
        public IActionResult OnPostDelete(int uid)
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToPage("/Account/Login");
            }
 
           
            if (HttpContext.Session.GetInt32("UserUID") == uid)
            {
                TempData["ErrorMessage"] = "You cannot delete your own account.";
                return RedirectToPage();
            }
 
            try
            {
                _db.ExecuteNonQuery(
                    "DELETE FROM [User] WHERE UID = @uid",
                    new SqlParameter[] { new SqlParameter("@uid", uid) });
                TempData["SuccessMessage"] = "Account deleted.";
            }
            catch (SqlException)
            {
               
                TempData["ErrorMessage"] = "Cannot delete this account because it has reports or claims.";
            }
 
            return RedirectToPage();
        }
 
     
        private void LoadUsers()
        {
            DataTable table = _db.ExecuteQuery(@"
                SELECT * FROM (
                    SELECT U.UID,
                           U.FName + ' ' + U.LName AS FullName,
                           U.Email,
                           ISNULL(U.Phone_Number, '') AS Phone,
                           CASE WHEN A.UID  IS NOT NULL THEN 'Admin'
                                WHEN SF.UID IS NOT NULL THEN 'Staff'
                                WHEN ST.UID IS NOT NULL THEN 'Student' END AS Role,
                           COALESCE(A.Admin_Level, SF.Department, ST.Major, '') AS Detail
                    FROM [User] U
                    LEFT JOIN Admin   A  ON A.UID  = U.UID
                    LEFT JOIN Staff   SF ON SF.UID = U.UID
                    LEFT JOIN Student ST ON ST.UID = U.UID
                ) X
                WHERE (@role = '' OR X.Role = @role)
                  AND (@term = '' OR X.FullName LIKE '%' + @term + '%' OR X.Email LIKE '%' + @term + '%')
                ORDER BY X.Role, X.FullName",
                new SqlParameter[]
                {
                    new SqlParameter("@role", RoleFilter ?? ""),
                    new SqlParameter("@term", (SearchTerm ?? "").Trim())
                });
 
            Users = new List<UserRow>();
            foreach (DataRow row in table.Rows)
            {
                Users.Add(new UserRow(
                    row["FullName"].ToString()!,
                    row["Email"].ToString()!,
                    row["Phone"].ToString()!,
                    row["Role"].ToString()!,
                    row["Detail"].ToString()!,
                    Convert.ToInt32(row["UID"])));
            }
        }
 
       
        public record UserRow(string FullName, string Email, string Phone, string Role, string Detail, int Uid);
 
        public class NewAccountInput
        {
            [Required, StringLength(50)]
            public string FirstName { get; set; } = string.Empty;
 
            [Required, StringLength(50)]
            public string LastName { get; set; } = string.Empty;
 
            [Required, EmailAddress]
            public string Email { get; set; } = string.Empty;
 
            [Required, Phone]
            public string Phone { get; set; } = string.Empty;
 
            [Required]
            public string Role { get; set; } = "Student";
 
            [Required]
            public string RoleDetail { get; set; } = string.Empty;
 
           
            public int? StudentId { get; set; }
 
            [Required, MinLength(8), DataType(DataType.Password)]
            public string Password { get; set; } = string.Empty;
        }
    }
}