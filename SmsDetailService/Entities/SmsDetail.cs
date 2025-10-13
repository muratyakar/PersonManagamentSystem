namespace SmsDetailService.Entities
{
    public class SmsDetail
    {
        public int Id { get; set; }
        public int? PersonelId { get; set; }
        public int? SmsId { get; set; }
        public DateTime? SendAt { get; set; }
        public bool Locked { get; set; }
        public bool Deleted { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
