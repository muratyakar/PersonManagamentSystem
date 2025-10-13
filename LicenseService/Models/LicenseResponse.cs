namespace LicenseService.Models
{
    public class LicenseResponse
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string LicenseName { get; set; } = null!;
        public int LicenseClass { get; set; }
        public string? Description { get; set; }

        public bool Locked { get; set; }
        public bool Deleted { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? Updated { get; set; }
    }
}
