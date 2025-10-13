namespace SmsSettingsService.Entities
{
    public class SmsSetting
    {
        public int Id { get; set; }
        public int? CompanyId { get; set; }
        public int? CreditsLoaded { get; set; }
        public int? CreditsUsed { get; set; }
        public int? CreditsRemaining { get; set; }
        public string? SmsUser { get; set; }
        public string? SmsPassword { get; set; }
        public string? SmsOr { get; set; }
        public string? SmsOriginator { get; set; }
        public bool? Locked { get; set; }
        public bool? Deleted { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? BranchId { get; set; }
    }
}
