namespace SalaryService.Entities
{
    public class Salary
    {
        public int Id { get; set; }
        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }
        public int? DepartmentId { get; set; }
        public int? EmployeeId { get; set; }

        public int? MinumumWage { get; set; }
        public int? SalaryType { get; set; }
        public decimal? Amount { get; set; }
        public string? Currency { get; set; }
        public string? PaymentPeriod { get; set; }

        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string? Description { get; set; }

        public bool IsLocked { get; set; }
        public bool IsDeleted { get; set; }

        public string? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public int? ApprovalProcessId { get; set; }
        public string? ApprovalNote { get; set; }
        public string? ApprovalCode { get; set; }
        public bool IsApproved { get; set; }
        public bool IsRejected { get; set; }
    }
}
