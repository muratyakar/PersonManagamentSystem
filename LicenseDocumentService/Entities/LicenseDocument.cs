namespace LicenseDocumentService.Entities
{
    public class LicenseDocument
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
        public int? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
