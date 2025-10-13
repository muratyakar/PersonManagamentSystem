namespace DepartmentUnitService.Models
{
    public class DepartmentUnitRequest
    {
        public int Type { get; set; }
        public string UnitName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? ManagerId { get; set; }
        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }
        public int? ParentUnitId { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
