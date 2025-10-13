namespace SmsApprovalService.Models
{
    public class SmsApprovalRequest
    {
        public int DocumentApprovalId { get; set; }
        public int PersonelId { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime? SentTime { get; set; }
        public string? Message { get; set; }
        public string? ApprovalCode { get; set; }
        public bool? IsRejected { get; set; }
        public int? SmsId { get; set; }
    }
}
