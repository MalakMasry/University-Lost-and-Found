namespace LostandFoundWeb.Models
{
    public class ItemReport
    {
        public int ReportID { get; set; }
        public string ReportType { get; set; } = string.Empty;

        public int IID { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string? ItemDesc { get; set; }
        public string ItemStatus { get; set; } = "Unclaimed";
        public string ReportStatus { get; set; } = "Pending";
        public string? HoldingLocation { get; set;}

        public int CID { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        public int LID { get; set; }
        public string LocationDisplay { get; set; } = string.Empty;

        public DateTime Date { get; set; }
        public TimeSpan Time { get; set; }

        public int StudentUID { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string? ReviewedByStaffName { get; set; }
    }
}