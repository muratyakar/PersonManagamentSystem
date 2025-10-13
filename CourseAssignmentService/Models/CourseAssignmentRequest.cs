namespace CourseAssignmentService.Models
{
    public class CourseAssignmentRequest
    {
        public int PersonId { get; set; }
        public int CourseId { get; set; }
        public string? Description { get; set; }
        public DateTime? CompletionDate { get; set; }
    }
}
