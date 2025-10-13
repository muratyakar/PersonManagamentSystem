namespace DocumentControlTypeService.Models
{
    public class DocumentControlTypeRequest
    {
        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }
        public string ControlTypeName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
