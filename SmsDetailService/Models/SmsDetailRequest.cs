namespace SmsDetailService.Models
{
    public class SmsDetailRequest
    {
        public int? PersonelId { get; set; }
        public int? SmsId { get; set; }
        public DateTime? SendAt { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
    }
}
