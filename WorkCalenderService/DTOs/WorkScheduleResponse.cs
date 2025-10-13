namespace PersonWorkScheduleService.DTOs
{
    public class WorkScheduleResponse
    {
        public int Id { get; set; }
        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }
        public int? UnitId { get; set; }
        public int? PersonelId { get; set; }
        public int? WorkCalendarId { get; set; }
        public DateTime? ValidityStartDate { get; set; }
        public DateTime? ValidityEndDate { get; set; }
        public string? ApprovalNote { get; set; }
        public bool? IsApproved { get; set; }
        public bool? IsRejected { get; set; }
    }
}
