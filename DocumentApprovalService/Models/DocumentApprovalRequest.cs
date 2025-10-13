namespace DocumentApprovalService.Models
{
    public class DocumentApprovalRequest
    {
        public int? DocumentUploadId { get; set; }
        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }
        public int? DepartmentId { get; set; }
        public int? DocumentTypeId { get; set; }
        public string? FileName { get; set; }
        public string? FilePath { get; set; }
        public string? FileNameZipPath { get; set; }
        public int? PersonelId { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? ApprovalText { get; set; }
        public bool? IsApproved { get; set; }
        public string? ApprovalName { get; set; }
        public bool? IsRejected { get; set; }
        public string? RejectionReason { get; set; }
        public string? DocumentSigner { get; set; }
        public DateTime? DocumentSignedDate { get; set; }
        public string? DocumentUploader { get; set; }
        public string? DocumentResender { get; set; }
        public int? DocumentStatus { get; set; }
    }
}
