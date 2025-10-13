namespace DocumentControlService.Dtos
{
    public class DocumentControlResponse
    {
        public int Id { get; set; }
        public int PersonelId { get; set; }
        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }
        public int? DocumentControlTypeId { get; set; }
        public int? DocumentControlListId { get; set; }
        public bool? Exists { get; set; }
        public DateTime? UploadDate { get; set; }
        public string? ImagePath { get; set; }
        public string? Description { get; set; }
        public bool IsLocked { get; set; }
        public bool IsDeleted { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
