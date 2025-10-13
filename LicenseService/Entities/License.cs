namespace LicenseService.Entities
{
    public class License
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string LicenseName { get; set; } = null!;
        public int LicenseClass { get; set; }
        public string? Description { get; set; }

        public bool Locked { get; set; }
        public bool Deleted { get; set; }

        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
