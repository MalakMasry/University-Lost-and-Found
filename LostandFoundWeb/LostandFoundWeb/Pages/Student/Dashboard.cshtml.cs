using System.Data;
using LostandFoundWeb.Data;
using LostandFoundWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LostandFoundWeb.Pages.Student
{
    public class DashboardModel : PageModel
    {
        private readonly DbHelper _db;
        public DashboardModel(DbHelper db) => _db = db;

        public int ReportsSubmitted { get; set; }
        public int PendingClaims { get; set; }
        public int ClaimedItems { get; set; }
        public List<ItemReport> Reports { get; } = new();

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetInt32("UserUID") == null) return RedirectToPage("/Account/Login");
            int? sid = HttpContext.Session.GetInt32("StudentSID");
            if (sid == null) return RedirectToPage("/Index");

            // Summary counts. A claimed item is a claim that staff approved.
            DataRow counts = _db.ExecuteQuery(@"
SELECT (SELECT COUNT(*) FROM Lost_item_report  WHERE SID = @SID)
     + (SELECT COUNT(*) FROM Found_item_report WHERE SID = @SID) AS ReportsSubmitted,
       (SELECT COUNT(*) FROM Claim_request WHERE SID = @SID AND [Status] = 'Pending')  AS PendingClaims,
       (SELECT COUNT(*) FROM Claim_request WHERE SID = @SID AND [Status] = 'Approved') AS ClaimedItems;",
                SidParameter(sid.Value)).Rows[0];
            ReportsSubmitted = (int)counts["ReportsSubmitted"];
            PendingClaims = (int)counts["PendingClaims"];
            ClaimedItems = (int)counts["ClaimedItems"];

            // The student's lost and found reports, newest first
            DataTable reports = _db.ExecuteQuery(@"
SELECT N'Lost' AS ReportType, r.LRID AS ReportID, i.Item_Name AS ItemName, r.[Date] AS ReportDate, r.[Status] AS ReportStatus
FROM Lost_item_report r
JOIN Item i ON i.IID = r.IID
WHERE r.SID = @SID
UNION ALL
SELECT N'Found', r.FRID, i.Item_Name, r.[Date], r.[Status]
FROM Found_item_report r
JOIN Item i ON i.IID = r.IID
WHERE r.SID = @SID
ORDER BY ReportDate DESC;", SidParameter(sid.Value));

            foreach (DataRow row in reports.Rows)
            {
                Reports.Add(new ItemReport
                {
                    ReportType = (string)row["ReportType"],
                    ReportID = (int)row["ReportID"],
                    ItemName = (string)row["ItemName"],
                    Date = (DateTime)row["ReportDate"],
                    ReportStatus = (string)row["ReportStatus"]
                });
            }
            return Page();
        }

        // A new parameter for each query: one SqlParameter cannot be used in two commands.
        private static SqlParameter[] SidParameter(int sid) =>
            new[] { new SqlParameter("@SID", SqlDbType.Int) { Value = sid } };
    }
}
