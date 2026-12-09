namespace LostandFoundWeb.Models
{
    public class Category
    {
        public int CID { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? CategoryDesc { get; set; }
    }

    public class Location
    {
        public int LID { get; set; }
        public string Building { get; set; } = string.Empty;
        public string Floor { get; set; } = string.Empty;
        public string? Zone { get; set; }
        public string RoomNum { get; set; } = string.Empty;

        public string DisplayName
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(Zone) && !string.IsNullOrEmpty(Floor))
                {
                    char floorCode = char.ToUpper(Floor[0]);
                    return $"{Building} - {floorCode}{RoomNum}-{Zone.ToUpper()}";
                }
                return $"{Building} - {Floor} - {RoomNum}";
            }
        }
    }
}