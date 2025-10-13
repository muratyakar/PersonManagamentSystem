namespace LanguageSkillService.DTOs
{
    public class LanguageSkillResponseDto
    {
        public int Id { get; set; }
        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }
        public int? DepartmentId { get; set; }
        public int? PersonId { get; set; }
        public int? LanguageId { get; set; }
        public int? LanguageLevel { get; set; }
        public string? Description { get; set; }

        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set;}
    }
}
