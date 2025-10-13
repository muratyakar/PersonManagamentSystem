namespace TaskService.Entities
{
    public class Task
    {
        public int Id { get; set; }
        public string? TaskCode { get; set; }
        public string? TaskName { get; set; }
        public string? Description { get; set; }
        public int? CompanyId { get; set; }
        public bool IsLocked { get; set; }
        public bool IsDeleted { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
