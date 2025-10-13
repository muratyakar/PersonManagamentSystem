namespace DocumentControlListService.Models
{
    public class DocumentControlListResponse
    {
        public int Id { get; set; }
        public int? DocumentControlTypeId { get; set; }
        public int? DocumentTypeId { get; set; }
        public bool IsMandatory { get; set; }
        public bool Locked { get; set; }
        public bool Deleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
