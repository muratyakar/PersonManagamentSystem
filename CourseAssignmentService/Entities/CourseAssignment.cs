namespace CourseAssignmentService.Entities
{
    public class CourseAssignment
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int? BranchId { get; set; }
        public int? DepartmentId { get; set; }
        public int PersonId { get; set; }
        public int CourseId { get; set; }

        public int Status { get; set; }
        public int EvaluationScore { get; set; }
        public DateTime? CompletionDate { get; set; }
        public string? Description { get; set; }

        public bool Locked { get; set; }
        public bool Deleted { get; set; }

        public string? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public int? ApprovalProcessId { get; set; }
        public int? ApprovalStage { get; set; }
        public string? ApprovalText { get; set; }
        public bool IsApproved { get; set; }
        public bool IsRejected { get; set; }
    }
}
