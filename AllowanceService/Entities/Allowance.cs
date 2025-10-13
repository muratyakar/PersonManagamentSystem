namespace AllowanceService.Entities
{
    public class Allowance
    {
        public int Id { get; set; }
        public int? FirmId { get; set; }
        public int? BranchId { get; set; }
        public int? DeparmentId { get; set; }
        public int? PersonelId { get; set; }
        public DateTime? Date { get; set; }
        public DateTime? NextDate { get; set; }
        public DateTime? LastDate { get; set; }
        public string? Type { get; set; }
        public int? PaymentType { get; set; }
        public string? Description { get; set; }
        public bool? IsPaid { get; set; }
        public int? InstallmentCount { get; set; }
        public decimal? Rate { get; set; }
        public decimal? Amount { get; set; }
        public string? Image { get; set; }
        public string? EmailStatus { get; set; }
        public int? ChildBirthCount { get; set; }
        public DateTime? ChildBirtDate { get; set; }
        public int? ChildCount { get; set; }
        public DateTime? AidStartDate { get; set; }
        public DateTime? AidEndDate { get; set; }
        public DateTime? TravelStartDate { get; set; }
        public DateTime? TravelEndDate { get; set; }
        public string? TravelLocation { get; set; }

        public bool Locked { get; set; }
        public bool Deleted { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }


        public int? ApprovalProcessId { get; set; }
        public int? ApprovalStep { get; set; }
        public string? ApprovalNote { get; set; }
        public bool? Approved { get; set; }
        public bool? Rejected { get; set; }
    }
}
