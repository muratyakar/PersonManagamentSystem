namespace SmsSettingsService.DTOs
{
    public class SmsSettingCreateDto
    {
        public int? CompanyId { get; set; }
        public int? CreditsLoaded { get; set; }
        public int? CreditsUsed { get; set; }
        public int? CreditsRemaining { get; set; }
        public string? SmsUser { get; set; }
        public string? SmsPassword { get; set; }
        public string? SmsOr { get; set; }
        public string? SmsOriginator { get; set; }
        public int? BranchId { get; set; }
    }
}
