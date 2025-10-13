namespace DocumentDataService.Models
{
    public class DocumentDataResponse
    {
        public int Id { get; set; }
        public int DocumentTypeId { get; set; }
        public int? CompanyId { get; set; }
        public string DocumentNumber { get; set; } = null!;
        public DateTime? RublicationDate { get; set; }
        public DateTime? RevisionDate { get; set; }
        public string? RevisionNumber { get; set; }
        public bool IsTopSectionVisible { get; set; }
        public bool IsCompanyVisible { get; set; }
        public bool IsPersonelVisible { get; set; }
        public bool IsSignatureVisible { get; set; }
        public string? HashedValue { get; set; }
        public string? Content { get; set; }
        public bool Locked { get; set; }
        public bool Deleted { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
