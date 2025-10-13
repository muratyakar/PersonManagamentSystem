namespace LicenseDocumentService.DTOs
{
    public class LicenseDocumentResponse
    {
        public Guid Id { get; set; }
        public int CompanyId { get; set; }
        public int PersonelId { get; set; }
        public int? DepartmentId { get; set; }
        public int? BranchId { get; set; }
        public int? LicenseTypeId { get; set; }
        public string? LicenseNumber { get; set; }
        public DateTime Date { get; set; }
        public string? FilePath { get; set; }
        public bool Locked { get; set; }
        public bool Deleted { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
