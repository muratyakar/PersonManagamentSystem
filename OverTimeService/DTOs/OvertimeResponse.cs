namespace OvertimeService.DTOs
{
    public class OvertimeResponse
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int BranchId { get; set; }
        public int UnitId { get; set; }
        public int PersonelId { get; set; }
        public DateTime OvertimeStart { get; set; }
        public DateTime OvertimeEnd { get; set; }
        public string? OvertimeTypeName { get; set; }
        public string? Description { get; set; }
        public double TotalHours { get; set; }
        public int TotalMinutes { get; set; }
        public bool IsApproved { get; set; }
        public bool IsRejected { get; set; }
        public string? ApprovalNote { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
