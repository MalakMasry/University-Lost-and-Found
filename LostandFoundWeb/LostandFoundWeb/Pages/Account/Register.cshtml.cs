using System.ComponentModel.DataAnnotations;
using System.Data;
using LostandFoundWeb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LostandFoundWeb.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly DbHelper _db;

        public RegisterModel(DbHelper db)
        {
            _db = db;
        }

        [BindProperty, Required(ErrorMessage = "Enter a first name")]
        public string FirstName { get; set; } = string.Empty;

        [BindProperty, Required(ErrorMessage = "Enter a last name")]
        public string LastName { get; set; } = string.Empty;

        [BindProperty, Required(ErrorMessage = "Enter a university email"), EmailAddress]
        public string Email { get; set; } = string.Empty;

        [BindProperty, Required(ErrorMessage = "Enter a phone number")]
        public string Phone { get; set; } = string.Empty;

        [BindProperty, Required]
        public string AccountType { get; set; } = "Student";

        [BindProperty]
        public string? MajorOrDepartment { get; set; }

        [BindProperty, Required, MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [BindProperty, Required, Compare(nameof(Password), ErrorMessage = "Passwords do not match")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty;

        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }

        public IActionResult OnGet()
        {
            int? uid = HttpContext.Session.GetInt32("UserUID");
            string? role = HttpContext.Session.GetString("UserRole");
            if (uid == null)
            {
                return RedirectToPage("/Account/Login");
            }
            if (role != "Admin")
            {
                return RedirectToPage("/Index");
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            int? uid = HttpContext.Session.GetInt32("UserUID");
            string? role = HttpContext.Session.GetString("UserRole");
            if (uid == null)
            {
                return RedirectToPage("/Account/Login");
            }
            if (role != "Admin")
            {
                return RedirectToPage("/Index");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (AccountType != "Student" && AccountType != "Staff" && AccountType != "Admin")
            {
                ModelState.AddModelError(nameof(AccountType), "Select a valid account type.");
                return Page();
            }

            if ((AccountType == "Student" || AccountType == "Staff") && string.IsNullOrWhiteSpace(MajorOrDepartment))
            {
                ModelState.AddModelError(nameof(MajorOrDepartment), "Enter a major (for Student) or department (for Staff).");
                return Page();
            }

            string checkQuery = "SELECT 1 FROM [User] WHERE Email = @Email;";
            SqlParameter[] checkParameters =
            {
                new SqlParameter("@Email", Email.Trim())
            };
            DataTable existing = _db.ExecuteQuery(checkQuery, checkParameters);

            if (existing.Rows.Count > 0)
            {
                ModelState.AddModelError(nameof(Email), "An account with this email already exists.");
                return Page();
            }

            string hashedPassword = PasswordHelper.HashPassword(Password);

            using SqlConnection conn = _db.GetConnection();
            conn.Open();
            using SqlTransaction tx = conn.BeginTransaction();

            try
            {
                string insertUserSql = @"
                    INSERT INTO [User] (FName, LName, Email, Phone_Number, [Password])
                    OUTPUT INSERTED.UID
                    VALUES (@FName, @LName, @Email, @Phone_Number, @Password);";

                int newUid;
                using (SqlCommand userCmd = new SqlCommand(insertUserSql, conn, tx))
                {
                    userCmd.Parameters.AddWithValue("@FName", FirstName.Trim());
                    userCmd.Parameters.AddWithValue("@LName", LastName.Trim());
                    userCmd.Parameters.AddWithValue("@Email", Email.Trim());
                    userCmd.Parameters.AddWithValue("@Phone_Number", Phone.Trim());
                    userCmd.Parameters.AddWithValue("@Password", hashedPassword);

                    newUid = Convert.ToInt32(userCmd.ExecuteScalar());
                }

                if (AccountType == "Student")
                {
                    string nextSidSql = "SELECT ISNULL(MAX(SID), 0) + 1 FROM Student;";
                    int newSid;
                    using (SqlCommand sidCmd = new SqlCommand(nextSidSql, conn, tx))
                    {
                        newSid = Convert.ToInt32(sidCmd.ExecuteScalar());
                    }

                    string insertStudentSql = "INSERT INTO Student (SID, Major, UID) VALUES (@SID, @Major, @UID);";
                    using SqlCommand subCmd = new SqlCommand(insertStudentSql, conn, tx);
                    subCmd.Parameters.AddWithValue("@SID", newSid);
                    subCmd.Parameters.AddWithValue("@Major", MajorOrDepartment!.Trim());
                    subCmd.Parameters.AddWithValue("@UID", newUid);
                    subCmd.ExecuteNonQuery();
                }
                else if (AccountType == "Staff")
                {
                    string insertStaffSql = "INSERT INTO Staff (UID, Department) VALUES (@UID, @Department);";
                    using SqlCommand subCmd = new SqlCommand(insertStaffSql, conn, tx);
                    subCmd.Parameters.AddWithValue("@UID", newUid);
                    subCmd.Parameters.AddWithValue("@Department", MajorOrDepartment!.Trim());
                    subCmd.ExecuteNonQuery();
                }
                else if (AccountType == "Admin")
                {
                    string adminLevel = string.IsNullOrWhiteSpace(MajorOrDepartment)
                        ? "Level 1"
                        : MajorOrDepartment.Trim();

                    string insertAdminSql = "INSERT INTO Admin (UID, Admin_Level) VALUES (@UID, @Admin_Level);";
                    using SqlCommand subCmd = new SqlCommand(insertAdminSql, conn, tx);
                    subCmd.Parameters.AddWithValue("@UID", newUid);
                    subCmd.Parameters.AddWithValue("@Admin_Level", adminLevel);
                    subCmd.ExecuteNonQuery();
                }

                tx.Commit();
            }
            catch (SqlException)
            {
                tx.Rollback();
                ErrorMessage = "Could not create the account. Please verify the details and try again.";
                return Page();
            }

            TempData["SuccessMessage"] = $"{AccountType} account created successfully for {Email.Trim()}.";
            return RedirectToPage("/Admin/ManageUsers");
        }
    }
}