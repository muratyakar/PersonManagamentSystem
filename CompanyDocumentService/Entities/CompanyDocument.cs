namespace CompanyDocumentService.Entities
{
    public class CompanyDocument
    {
        public int Id { get; set; }
        public int DocumentTypeId { get; set; }
        public int CompanyId { get; set; }
        public int? BranchId { get; set; }
        public bool IsLocked { get; set; }
        public bool IsDeleted { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
