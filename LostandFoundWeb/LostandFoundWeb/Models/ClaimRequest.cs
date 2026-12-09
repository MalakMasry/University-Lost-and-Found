namespace LostandFoundWeb.Models
{
    public class ClaimRequest
    {
        public int ClaimID { get; set; }
        public DateTime RequestDate { get; set; }
        public TimeSpan RequestTime { get; set; }

        public string ProofDesc { get; set; } = string.Empty;
        public string ClaimStatus { get; set; } = "Pending";

        public int IID { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string? HoldingLocation { get; set; }

        public int StudentUID { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string StudentEmail { get; set; } = string.Empty;

        public int? StaffUID { get; set; }
        public string? ReviewedByStaffName { get; set; }

        public int? HandoverID { get; set; }
        public DateTime? HandoverDate { get; set; }
    }
}