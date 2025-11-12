namespace BookManagementAPI.Models
{
    public class Nationality
    {
        public int NationalityId { get; set; }
        public string NationalityName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
