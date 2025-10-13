using CourseAssignmentService.Entities;
using CourseAssignmentService.Models;

namespace CourseAssignmentService.Utils
{
    public static class MappingExtensions
    {
        public static CourseAssignmentResponse MapToResponse(this CourseAssignment entity)
        {
            return new CourseAssignmentResponse
            {
                Id = entity.Id,
                PersonId = entity.PersonId,
                CourseId = entity.CourseId,
                Description = entity.Description,
                CompletionDate = entity.CompletionDate,
                ApprovalText = entity.ApprovalText,
                IsApproved = entity.IsApproved,
                IsRejected = entity.IsRejected,
            };
        }
    }
}
