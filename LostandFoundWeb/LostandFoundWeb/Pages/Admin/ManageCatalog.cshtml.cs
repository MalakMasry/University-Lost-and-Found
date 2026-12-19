using System.Data;
using LostandFoundWeb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LostandFoundWeb.Pages.Admin
{
    public class ManageCatalogModel : PageModel
    {
        private readonly DbHelper _db;

        public ManageCatalogModel(DbHelper db)
        {
            _db = db;
        }

        public DataTable Categories { get; set; } = new DataTable();

        
        [TempData]
        public string? Message { get; set; }

        
        [BindProperty]
        public string CategoryName { get; set; } = "";

        [BindProperty]
        public string? CategoryDesc { get; set; }

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToPage("/Account/Login");
            }

            LoadCategories();
            return Page();
        }

        
        public IActionResult OnPostAdd()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToPage("/Account/Login");
            }

            if (string.IsNullOrWhiteSpace(CategoryName))
            {
                Message = "Category name is required.";
                return RedirectToPage();
            }

            try
            {
                _db.ExecuteNonQuery(
                    "INSERT INTO Category (Category_Name, Category_Desc) VALUES (@name, @desc)",
                    new SqlParameter[]
                    {
                        new SqlParameter("@name", CategoryName.Trim()),
                        new SqlParameter("@desc", (object?)CategoryDesc ?? DBNull.Value)
                    });
                Message = "Category added.";
            }
            catch (SqlException)
            {
               
                Message = "Could not add category. The name may already exist.";
            }

            return RedirectToPage();
        }

        
        public IActionResult OnPostEdit(int id, string name, string? desc)
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToPage("/Account/Login");
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                Message = "Category name is required.";
                return RedirectToPage();
            }

            try
            {
                _db.ExecuteNonQuery(
                    "UPDATE Category SET Category_Name = @name, Category_Desc = @desc WHERE CID = @id",
                    new SqlParameter[]
                    {
                        new SqlParameter("@name", name.Trim()),
                        new SqlParameter("@desc", (object?)desc ?? DBNull.Value),
                        new SqlParameter("@id", id)
                    });
                Message = "Category updated.";
            }
            catch (SqlException)
            {
                Message = "Could not update category. The name may already exist.";
            }

            return RedirectToPage();
        }

        
        public IActionResult OnPostDelete(int id)
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToPage("/Account/Login");
            }

            try
            {
                _db.ExecuteNonQuery(
                    "DELETE FROM Category WHERE CID = @id",
                    new SqlParameter[] { new SqlParameter("@id", id) });
                Message = "Category deleted.";
            }
            catch (SqlException)
            {
                
                Message = "Cannot delete this category because items are using it.";
            }

            return RedirectToPage();
        }

        private void LoadCategories()
        {
            Categories = _db.ExecuteQuery(
                "SELECT CID, Category_Name, Category_Desc FROM Category ORDER BY Category_Name");
        }
    }
}