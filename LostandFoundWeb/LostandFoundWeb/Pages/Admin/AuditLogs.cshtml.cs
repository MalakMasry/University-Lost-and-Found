using System.Data;
using LostandFoundWeb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LostandFoundWeb.Pages.Admin
{
    public class AuditLogsModel : PageModel
    {
        private readonly DbHelper _db;

        public AuditLogsModel(DbHelper db)
        {
            _db = db;
        }

       
        [BindProperty(SupportsGet = true)]
        public string? TypeFilter { get; set; }     
        [BindProperty(SupportsGet = true)]
        public DateTime? FromDate { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? ToDate { get; set; }

     
        public DataTable Logs { get; set; } = new DataTable();

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToPage("/Account/Login");
            }

            string sql = @"
                SELECT A.ALID, A.[Date], A.[Time],
                       ISNULL(R.Record, 'No linked record') AS Record
                FROM Audit_log A
                LEFT JOIN (
                    SELECT ALID, 'Lost report' AS Type,
                           'Lost report ' + CAST(LRID AS NVARCHAR(10)) AS Record
                    FROM Lost_item_report WHERE ALID IS NOT NULL
                    UNION ALL
                    SELECT ALID, 'Found report',
                           'Found report ' + CAST(FRID AS NVARCHAR(10))
                    FROM Found_item_report WHERE ALID IS NOT NULL
                    UNION ALL
                    SELECT ALID, 'Claim',
                           'Claim ' + CAST(CRID AS NVARCHAR(10))
                    FROM Claim_request WHERE ALID IS NOT NULL
                    UNION ALL
                    SELECT ALID, 'Handover',
                           'Handover ' + CAST(HID AS NVARCHAR(10))
                    FROM Handover_report WHERE ALID IS NOT NULL
                ) R ON R.ALID = A.ALID
                WHERE (@type = '' OR R.Type = @type)
                  AND (@from IS NULL OR A.[Date] >= @from)
                  AND (@to   IS NULL OR A.[Date] <= @to)
                ORDER BY A.[Date] DESC, A.[Time] DESC, A.ALID DESC";

            SqlParameter fromParam = new SqlParameter("@from", SqlDbType.Date);
            fromParam.Value = FromDate.HasValue ? FromDate.Value.Date : DBNull.Value;

            SqlParameter toParam = new SqlParameter("@to", SqlDbType.Date);
            toParam.Value = ToDate.HasValue ? ToDate.Value.Date : DBNull.Value;

            Logs = _db.ExecuteQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@type", TypeFilter ?? ""),
                fromParam,
                toParam
            });

            return Page();
        }
    }
}