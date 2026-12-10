using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LostandFoundWeb.Pages.Admin
{
    public class ManageUsersModel : PageModel
    {
        // Filter bar (read from the query string, so the URL can be shared)
        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? RoleFilter { get; set; }

        // Add account form
        [BindProperty]
        public NewAccountInput Input { get; set; } = new();

        // Rows shown in the table
        public List<UserRow> Users { get; set; } = new();

        // Options for the second dropdown, by role (keys are lowercase on purpose).
        // PHASE 2: load these from the database instead.
        public Dictionary<string, string[]> DetailOptions { get; } = new()
        {
            ["student"] = new[] { "CSAI", "Engineering", "Science", "Business" },
            ["staff"] = new[] { "Campus Security", "Student Affairs", "Facilities", "IT Support" },
            ["admin"] = new[] { "Level 1", "Level 2" }
        };

        public void OnGet()
        {
            // PHASE 1: sample rows, filtered in memory so the filter bar works.
            // PHASE 2: replace with the account listing query.
            var users = SampleUsers();

            if (!string.IsNullOrWhiteSpace(RoleFilter))
            {
                users = users.Where(u => u.Role == RoleFilter).ToList();
            }

            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                var term = SearchTerm.Trim();
                users = users.Where(u =>
                    u.FullName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    u.Email.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            Users = users;
        }

        public IActionResult OnPostCreateUser()
        {
            // PHASE 1: GUI only, nothing is saved.
            // PHASE 2: insert into User, then into Student, Staff or Admin
            // (same key), then reload the page.
            return RedirectToPage();
        }

        private static List<UserRow> SampleUsers() => new()
        {
            new("Malak Masry", "s-malak.masry@zewailcity.edu.eg", "01012345678", "Student", "CSAI"),
            new("Omar Khaled", "s-omar.khaled@zewailcity.edu.eg", "01098765432", "Student", "Engineering"),
            new("Salma Adel", "s-salma.adel@zewailcity.edu.eg", "01155550123", "Student", "Science"),
            new("Ahmed Hassan", "a.hassan@zewailcity.edu.eg", "01123456789", "Staff", "Campus Security"),
            new("Mona Fathy", "m.fathy@zewailcity.edu.eg", "01277770456", "Staff", "Student Affairs"),
            new("Nour El-Din", "admin.nour@zewailcity.edu.eg", "01234567890", "Admin", "Level 1")
        };

        public record UserRow(string FullName, string Email, string Phone, string Role, string Detail);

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

            [Required, MinLength(8), DataType(DataType.Password)]
            public string Password { get; set; } = string.Empty;
        }
    }
}
