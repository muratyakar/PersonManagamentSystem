namespace SmsService.Entities
{
    public class Sms
    {
        public int Id { get; set; }
        public int? CompanyId { get; set; }
        public int? PersonelCount { get; set; }
        public int? CreditCount { get; set; }
        public DateTime? SmsSentTime { get; set; }
        public string? MessageContent { get; set; }
        public string? TrackingCode { get; set; }
        public bool Locked { get; set; }
        public bool Deleted { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
