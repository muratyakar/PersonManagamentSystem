namespace DocumentGroupService.Entities
{
    public class DocumentGroup
    {
        public int Id { get; set; }
        public string GroupName { get; set; } = string.Empty;
        public int? Order { get; set; }
        public bool Locked { get; set; }
        public bool Deleted { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
