namespace SmsApprovalService.Models
{
    public class SmsApprovalResponse
    {
        public int Id { get; set; }
        public int DocumentApprovalId { get; set; }
        public int PersonelId { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime? SentTime { get; set; }
        public string? Message { get; set; }
        public string? ApprovalCode { get; set; }
        public bool? IsRejected { get; set; }
        public int? SmsId { get; set; }
        public bool Locked { get; set; }
        public bool Deleted { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
