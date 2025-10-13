namespace DocumentGroupService.Models
{
    public class DocumentGroupRequest
    {
        public string GroupName { get; set; } = string.Empty;
        public int? Order { get; set; }
    }
}
