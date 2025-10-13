namespace ExpenseService.Entities
{
    public class Expense
    {
        public int Id { get; set; }
        public string Code { get; set; } = Guid.NewGuid().ToString();
        public int CompanyId { get; set; }
        public int? BranchId { get; set; }
        public int? UnitId { get; set; }
        public int PersonelId { get; set; }
        public string? Description { get; set; }
        public int ReceipCount { get; set; }
        public decimal Amount { get; set; }
        public bool? IsPaid { get; set; }
        public int? ApprovalProcessId { get; set; }
        public string? ApprovalNote { get; set; }
        public int ApprovalStep { get; set; }
        public bool IsApproved { get; set; }
        public bool IsRejected { get; set; }
        public bool IsLocked { get; set; } = false;
        public bool IsDeleted { get; set; } = false;
        public string? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
