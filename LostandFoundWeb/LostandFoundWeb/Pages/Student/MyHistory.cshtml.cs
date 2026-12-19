using System.Data;
using LostandFoundWeb.Data;
using LostandFoundWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LostandFoundWeb.Pages.Student
{
    public class HistoryRow
    {
        public string ItemName { get; set; } = "";
        public string RequestType { get; set; } = "";
        public DateTime Date { get; set; }
        public string Status { get; set; } = "";
    }

    public class MyHistoryModel : PageModel
    {
        private readonly DbHelper _db;
        public MyHistoryModel(DbHelper db) => _db = db;

        public List<HistoryRow> Requests { get; } = new();
        public List<ClaimRequest> ClaimedItems { get; } = new();

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetInt32("UserUID") == null) return RedirectToPage("/Account/Login");
            int? sid = HttpContext.Session.GetInt32("StudentSID");
            if (sid == null) return RedirectToPage("/Index");

            // Everything the student submitted: lost reports, found reports and claims
            DataTable requests = _db.ExecuteQuery(@"
SELECT N'Lost report' AS RequestType, i.Item_Name AS ItemName, r.[Date] AS RequestDate, r.[Status] AS RequestStatus
FROM Lost_item_report r
JOIN Item i ON i.IID = r.IID
WHERE r.SID = @SID
UNION ALL
SELECT N'Found report', i.Item_Name, r.[Date], r.[Status]
FROM Found_item_report r
JOIN Item i ON i.IID = r.IID
WHERE r.SID = @SID
UNION ALL
SELECT N'Claim', i.Item_Name, cr.[Date], cr.[Status]
FROM Claim_request cr
JOIN Found_item_report f ON f.FRID = cr.FRID
JOIN Item i ON i.IID = f.IID
WHERE cr.SID = @SID
ORDER BY RequestDate DESC;", SidParameter(sid.Value));

            foreach (DataRow row in requests.Rows)
            {
                Requests.Add(new HistoryRow
                {
                    RequestType = (string)row["RequestType"],
                    ItemName = (string)row["ItemName"],
                    Date = (DateTime)row["RequestDate"],
                    Status = (string)row["RequestStatus"]
                });
            }

            // Approved claims. HandoverDate is empty until staff hand the item over.
            DataTable claimed = _db.ExecuteQuery(@"
SELECT cr.CRID, i.Item_Name, h.[Date] AS HandoverDate
FROM Claim_request cr
JOIN Found_item_report f ON f.FRID = cr.FRID
JOIN Item i ON i.IID = f.IID
LEFT JOIN Handover_report h ON h.HID = cr.HID
WHERE cr.SID = @SID AND cr.[Status] = 'Approved'
ORDER BY cr.[Date] DESC;", SidParameter(sid.Value));

            foreach (DataRow row in claimed.Rows)
            {
                ClaimedItems.Add(new ClaimRequest
                {
                    ClaimID = (int)row["CRID"],
                    ItemName = (string)row["Item_Name"],
                    HandoverDate = row["HandoverDate"] as DateTime?
                });
            }
            return Page();
        }

        // A new parameter for each query: one SqlParameter cannot be used in two commands.
        private static SqlParameter[] SidParameter(int sid) =>
            new[] { new SqlParameter("@SID", SqlDbType.Int) { Value = sid } };
    }
}
