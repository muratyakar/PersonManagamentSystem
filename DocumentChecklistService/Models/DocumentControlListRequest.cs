namespace DocumentControlListService.Models
{
    public class DocumentControlListRequest
    {
        public int? DocumentControlTypeId { get; set; }
        public int? DocumentTypeId { get; set; }
        public bool IsMandatory { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
