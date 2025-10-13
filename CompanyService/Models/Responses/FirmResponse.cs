namespace CompanyService.Models.Responses
{
    public class FirmResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Address { get; set; }
        public string? CompanyName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Web { get; set; }
        public bool Accepted { get; set; }
        public int Kontur { get; set; }
    }
}
