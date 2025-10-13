namespace DepartmentUnitService.Models
{
    public class DepartmentUnitResponse
    {
        public int Id { get; set; }
        public int Type { get; set; }
        public string UnitName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? ManagerId { get; set; }
        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }
        public int? ParentUnitId { get; set; }
        public bool Locked { get; set; }
        public bool Deleted { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
