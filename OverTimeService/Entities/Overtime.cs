using OvertimeService.Enums;

namespace OvertimeService.Entities
{
    public class Overtime
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int? BranchId { get; set; }
        public int? UnitId { get; set; }
        public int PersonelId { get; set; }
        public DateTime OvertimeStart { get; set; }
        public DateTime OvertimeEnd { get; set; }
        public double TotalHours { get; set; }
        public int TotalMinutes { get; set; }
        public OvertimeType Type { get; set; }
        public bool MailSent { get; set; }
        public string? Description { get; set; }
        public int? ApprovalProcessId { get; set; }
        public int? ApprovalStage { get; set; }
        public string? ApprovalNote { get; set; }
        public bool IsApproved { get; set; }
        public bool IsRejected { get; set; }
        public bool IsLocked { get; set; }
        public bool IsDeleted { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
