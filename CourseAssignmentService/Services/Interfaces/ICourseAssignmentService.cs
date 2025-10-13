using CourseAssignmentService.Models;

namespace CourseAssignmentService.Services.Interfaces
{
    public interface ICourseAssignmentService
    {
        Task<CourseAssignmentResponse> CreateAsync(CourseAssignmentRequest request);
        Task<CourseAssignmentResponse?> GetByIdAsync(int id);
        Task<IEnumerable<CourseAssignmentResponse>> GetAllAsync();
        Task<IEnumerable<CourseAssignmentResponse>> GetByPersonIdAsync(int personId);
        Task UpdateAsync(int id, CourseAssignmentRequest request);
        Task DeleteAsync(int id);
    }
}
