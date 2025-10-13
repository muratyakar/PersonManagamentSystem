namespace LicenseService.Models
{
    public class LicenseRequest
    {
        public int CompanyId { get; set; }
        public string LicenseName { get; set; } = null!;
        public int LicenseClass { get; set; }
        public string? Description { get; set; }
    }
}
