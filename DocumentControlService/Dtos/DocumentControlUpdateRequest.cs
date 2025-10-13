namespace DocumentControlService.Dtos
{
    public class DocumentControlUpdateRequest
    {
        public int Id { get; set; }
        public bool? Exists { get; set; }
        public DateTime? UploadDate { get; set; }
        public string? ImagePath { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
