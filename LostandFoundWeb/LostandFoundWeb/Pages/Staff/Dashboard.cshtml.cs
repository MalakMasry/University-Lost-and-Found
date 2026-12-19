using System.Data;
using LostandFoundWeb.Data;
using Microsoft.AspNetCore.Mvc;

namespace LostandFoundWeb.Pages.Staff;

public class DashboardModel : StaffPageModel
{
    private readonly DbHelper _db;
    public DashboardModel(DbHelper db) => _db = db;

    public int PendingReports { get; private set; }
    public int PendingClaims { get; private set; }
    public int ReadyForPickup { get; private set; }
    public int CompletedHandovers { get; private set; }

    private const string CountsSql = @"
SELECT
  (SELECT COUNT(*) FROM Lost_item_report  WHERE [Status] = 'Pending')
+ (SELECT COUNT(*) FROM Found_item_report WHERE [Status] = 'Pending') AS PendingReports,
  (SELECT COUNT(*) FROM Claim_request WHERE [Status] = 'Pending') AS PendingClaims,
  (SELECT COUNT(*) FROM Claim_request WHERE [Status] = 'Approved' AND HID IS NULL) AS ReadyForPickup,
  (SELECT COUNT(*) FROM Handover_report) AS CompletedHandovers;";

    public IActionResult OnGet()
    {
        var guard = RequireStaff();
        if (guard != null) return guard;

        DataTable t = _db.ExecuteQuery(CountsSql);
        if (t.Rows.Count > 0)
        {
            DataRow r = t.Rows[0];
            PendingReports = Convert.ToInt32(r["PendingReports"]);
            PendingClaims = Convert.ToInt32(r["PendingClaims"]);
            ReadyForPickup = Convert.ToInt32(r["ReadyForPickup"]);
            CompletedHandovers = Convert.ToInt32(r["CompletedHandovers"]);
        }
        return Page();
    }
}