namespace CourseService.Models
{
    public class CourseResponse
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int? BranchId { get; set; }
        public int? DepartmentId { get; set; }
        public string CourseName { get; set; }
        public int CourseType { get; set; }
        public int? CourseDurationHour { get; set; }
        public int? CourseDurationDay { get; set; }
        public DateTime? CourseStartDate { get; set; }
        public DateTime? CourseEndDate { get; set; }
        public string InstructorName { get; set; }
        public string InstructorCompany { get; set; }
        public string CourseLocation { get; set; }
        public int? ValidityMonth { get; set; }
        public string Description { get; set; }
        public int? Order { get; set; }
        public bool Locked { get; set; }
        public bool Deleted { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
