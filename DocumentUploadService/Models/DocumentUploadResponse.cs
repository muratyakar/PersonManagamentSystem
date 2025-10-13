namespace DocumentUploadService.Models
{
    public class DocumentUploadResponse
    {
        public int Id { get; set; }
        public string FileName { get; set; } = null!;
        public string OriginalFileName { get; set; } = null!;
        public int CompanyId { get; set; }
        public bool Locked { get; set; }
        public bool Deleted { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
