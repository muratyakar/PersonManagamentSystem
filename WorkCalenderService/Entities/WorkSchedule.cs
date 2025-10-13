namespace PersonWorkScheduleService.Entities
{
    public class WorkSchedule
    {
        public int Id { get; set; }
        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }
        public int? UnitId { get; set; }
        public int? PersonelId { get; set; }
        public int? WorkCalendarId { get; set; }
        public DateTime? ValidityStartDate { get; set; }
        public DateTime? ValidityEndDate { get; set; }
        public bool Locked { get; set; }
        public bool Deleted { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public int? ApprovalProcessId { get; set; }
        public string? ApprovalStatus { get; set; }
        public string? ApprovalNote { get; set; }
        public bool? IsApproved { get; set; }
        public bool? IsRejected { get; set; }
    }
}
