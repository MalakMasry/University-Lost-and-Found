using System.Data;
using LostandFoundWeb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LostandFoundWeb.Pages.Admin
{
    public class ManageLocationsModel : PageModel
    {
        private readonly DbHelper _db;

        public ManageLocationsModel(DbHelper db)
        {
            _db = db;
        }

        public DataTable Locations { get; set; } = new DataTable();

        [TempData]
        public string? Message { get; set; }

        
        [BindProperty]
        public string Building { get; set; } = "";

        [BindProperty]
        public string RoomNumber { get; set; } = "";

        [BindProperty]
        public string Floor { get; set; } = "";  

        [BindProperty]
        public string Zone { get; set; } = "";

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToPage("/Account/Login");
            }

            LoadLocations();
            return Page();
        }

        
        public IActionResult OnPostAdd()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToPage("/Account/Login");
            }

            if (string.IsNullOrWhiteSpace(Building))
            {
                Message = "Building is required.";
                return RedirectToPage();
            }

            if (Floor != "G" && Floor != "F" && Floor != "S")
            {
                Message = "Floor must be G, F or S.";
                return RedirectToPage();
            }

            _db.ExecuteNonQuery(
                "INSERT INTO Location (Building, [Floor], Zone, Room_number) VALUES (@b, @f, @z, @r)",
                new SqlParameter[]
                {
                    new SqlParameter("@b", Building.Trim()),
                    new SqlParameter("@f", Floor),
                    new SqlParameter("@z", string.IsNullOrWhiteSpace(Zone) ? DBNull.Value : Zone),
                    new SqlParameter("@r", string.IsNullOrWhiteSpace(RoomNumber) ? DBNull.Value : RoomNumber.Trim())
                });

            Message = "Location added.";
            return RedirectToPage();
        }

        
        public IActionResult OnPostEdit(int id, string building, string floor, string zone, string roomNumber)
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToPage("/Account/Login");
            }

            if (string.IsNullOrWhiteSpace(building) || (floor != "G" && floor != "F" && floor != "S"))
            {
                Message = "Building is required and Floor must be G, F or S.";
                return RedirectToPage();
            }

            _db.ExecuteNonQuery(
                @"UPDATE Location
                  SET Building = @b, [Floor] = @f, Zone = @z, Room_number = @r
                  WHERE LID = @id",
                new SqlParameter[]
                {
                    new SqlParameter("@b", building.Trim()),
                    new SqlParameter("@f", floor),
                    new SqlParameter("@z", string.IsNullOrWhiteSpace(zone) ? DBNull.Value : zone),
                    new SqlParameter("@r", string.IsNullOrWhiteSpace(roomNumber) ? DBNull.Value : roomNumber.Trim()),
                    new SqlParameter("@id", id)
                });

            Message = "Location updated.";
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
                    "DELETE FROM Location WHERE LID = @id",
                    new SqlParameter[] { new SqlParameter("@id", id) });
                Message = "Location deleted.";
            }
            catch (SqlException)
            {
               
                Message = "Cannot delete this location because reports are using it.";
            }

            return RedirectToPage();
        }

        private void LoadLocations()
        {
            Locations = _db.ExecuteQuery(
                "SELECT LID, Building, [Floor], Zone, Room_number FROM Location ORDER BY Building, [Floor], Zone");
        }
    }
}