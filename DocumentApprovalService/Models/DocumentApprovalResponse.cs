namespace DocumentApprovalService.Models
{
    public class DocumentApprovalResponse
    {
        public int Id { get; set; }
        public string? FileName { get; set; }
        public string? FilePath { get; set; }
        public int? PersonelId { get; set; }
        public bool? IsApproved { get; set; }
        public string? ApprovalName { get; set; }
        public bool? IsRejected { get; set; }
        public string? RejectionReason { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
