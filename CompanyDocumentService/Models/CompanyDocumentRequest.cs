namespace CompanyDocumentService.Models
{
    public class CompanyDocumentRequest
    {
        public int DocumentTypeId { get; set; }
        public int CompanyId { get; set; }
        public int? BranchId { get; set; }
        public bool IsLocked { get; set; }
    }
}
