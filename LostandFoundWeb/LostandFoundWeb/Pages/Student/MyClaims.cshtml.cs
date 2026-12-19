using System.Data;
using LostandFoundWeb.Data;
using LostandFoundWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LostandFoundWeb.Pages.Student
{
    public class MyClaimsModel : PageModel
    {
        private readonly DbHelper _db;
        public MyClaimsModel(DbHelper db) => _db = db;

        public List<ClaimRequest> Claims { get; } = new();

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetInt32("UserUID") == null) return RedirectToPage("/Account/Login");
            int? sid = HttpContext.Session.GetInt32("StudentSID");
            if (sid == null) return RedirectToPage("/Index");

            SqlParameter[] parameters = { new SqlParameter("@SID", SqlDbType.Int) { Value = sid.Value } };
            DataTable claims = _db.ExecuteQuery(@"
SELECT cr.CRID, i.Item_Name, cr.[Date] AS ClaimDate, cr.Proof, cr.[Status] AS ClaimStatus
FROM Claim_request cr
JOIN Found_item_report f ON f.FRID = cr.FRID
JOIN Item i ON i.IID = f.IID
WHERE cr.SID = @SID
ORDER BY cr.[Date] DESC, cr.[Time] DESC;", parameters);

            foreach (DataRow row in claims.Rows)
            {
                Claims.Add(new ClaimRequest
                {
                    ClaimID = (int)row["CRID"],
                    ItemName = (string)row["Item_Name"],
                    RequestDate = (DateTime)row["ClaimDate"],
                    ProofDesc = (string)row["Proof"],
                    ClaimStatus = (string)row["ClaimStatus"]
                });
            }
            return Page();
        }
    }
}
