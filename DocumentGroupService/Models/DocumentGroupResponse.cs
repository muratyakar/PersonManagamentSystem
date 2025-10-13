namespace DocumentGroupService.Models
{
    public class DocumentGroupResponse
    {
        public int Id { get; set; }
        public string GroupName { get; set; } = string.Empty;
        public int? Order { get; set; }
        public bool Locked { get; set; }
        public bool Deleted { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
