namespace DocumentUploadService.Models
{
    public class DocumentUploadRequest
    {
        public string FileName { get; set; } = null!;
        public string OriginalFileName { get; set; } = null!;
        public int CompanyId { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
