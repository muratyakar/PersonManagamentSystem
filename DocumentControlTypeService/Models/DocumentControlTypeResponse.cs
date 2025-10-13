namespace DocumentControlTypeService.Models
{
    public class DocumentControlTypeResponse
    {
        public int Id { get; set; }
        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }
        public string? ControlTypeName { get; set; }
        public string? Description { get; set; }
        public bool Locked { get; set; }
        public bool Deleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
