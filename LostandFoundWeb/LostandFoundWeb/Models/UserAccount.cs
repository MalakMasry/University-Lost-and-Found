namespace LostandFoundWeb.Models
{
    public class UserAccount
    {
        public int UID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string? SID { get; set; }
        public string? Major { get; set; }
        public string? Department { get; set; }
        public int? AdminLevel { get; set; }
    }
}