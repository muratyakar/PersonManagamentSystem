namespace CourseAssignmentService.Models
{
    public class CourseAssignmentResponse
    {
        public int Id { get; set; }
        public int PersonId { get; set; }
        public int CourseId { get; set; }
        public string? Description { get; set; }
        public DateTime? CompletionDate { get; set; }
        public string? ApprovalText { get; set; }
        public bool IsApproved { get; set; }
        public bool IsRejected { get; set; }
    }
}
