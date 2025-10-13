namespace CompensationService.Models
{
    public class CompensationRequest
    {
        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }
        public int? DepartmentId { get; set; }
        public int? PersonelId { get; set; }
        public int? LeaveId { get; set; }
        public DateTime? CompensationDate { get; set; }
        public int? Duration { get; set; }
        public int? DurationHour { get; set; }
        public int? DurationMinute { get; set; }
        public string? Description { get; set; }
        public bool? Worked { get; set; }
        public int? ApprovalProcessId { get; set; }
        public int? ApprovalStage { get; set; }
        public string? ApprovalText { get; set; }
        public bool? Approved { get; set; }
        public bool? Rejected { get; set; }
    }
}
