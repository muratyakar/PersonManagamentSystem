namespace BranchService.Entities
{
    public class Branch
    {
        public int Id { get; set; }
        public string BranchName { get; set; } = null!;
        public string? SocialSecurityNumber { get; set; }
        public string? Address { get; set; }
        public int? CityId { get; set; }
        public string? District { get; set; }
        public string? WorkplaceName { get; set; }
        public string? WorkplaceAddress { get; set; }
        public string? Website { get; set; }
        public string? Email { get; set; }
        public string? ImagePath { get; set; }
        public bool? IsHeadOffice { get; set; }
        public bool? IsApproved { get; set; }
        public bool? IsMainBranch { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public string? TaxOfficeId { get; set; }
        public string? TaxNumber { get; set; }
        public string? KepAddress { get; set; }
        public int? CompanyId { get; set; }
        public int? AuthorizedPersonId { get; set; }
        public int? ContactPersonId { get; set; }
        public int? RoleId { get; set; }
        public bool? IsLocked { get; set; }
        public bool? IsDeleted { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
