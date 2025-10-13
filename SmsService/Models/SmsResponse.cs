namespace SmsService.Models
{
    public class SmsResponse
    {
        public int Id { get; set; }
        public int? CompanyId { get; set; }
        public int? PersonelCount { get; set; }
        public int? CreditCount { get; set; }
        public DateTime? SmsSentTime { get; set; }
        public string? MessageContent { get; set; }
        public string? TrackingCode { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
