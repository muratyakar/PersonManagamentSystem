namespace AllowanceService.Models
{
    public class AllowanceRequest
    {
        public int? FirmId { get; set; }
        public int? BranchId { get; set; }
        public int? DeparmentId { get; set; }
        public int? PersonelId { get; set; }
        public DateTime? Date { get; set; }
        public string? Type { get; set; }
        public string? Description { get; set; }
        public bool? IsPaid { get; set; }
        public string? TravelLocation { get; set; }
        public int? InstallmentCount { get; set; }
        public decimal? Rate { get; set; }
        public decimal? Amount { get; set; }
        public string? EmailStatus { get; set; }
    }
}
