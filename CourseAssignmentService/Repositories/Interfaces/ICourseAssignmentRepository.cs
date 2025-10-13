using CourseAssignmentService.Entities;

namespace CourseAssignmentService.Repositories.Interfaces
{
    public interface ICourseAssignmentRepository
    {
        Task<CourseAssignment> CreateAsync(CourseAssignment entity);
        Task<CourseAssignment?> GetByIdAsync(int id);
        Task<IEnumerable<CourseAssignment>> GetAllAsync();
        Task<IEnumerable<CourseAssignment>> GetByPersonIdAsync(int personId);
        Task DeleteAsync(int id);
        Task UpdateAsync(CourseAssignment entity);
    }
}
