namespace CompanyDocumentService.Models
{
    public class CompanyDocumentResponse
    {
        public int Id { get; set; }
        public int DocumentTypeId { get; set; }
        public int CompanyId { get; set; }
        public int? BranchId { get; set; }
        public bool IsLocked { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
