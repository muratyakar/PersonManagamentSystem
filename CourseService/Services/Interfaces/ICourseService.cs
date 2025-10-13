using CourseService.Models;

namespace CourseService.Services.Interfaces
{
    public interface ICourseService
    {
        Task<List<CourseResponse>> GetAllAsync();
        Task<CourseResponse?> GetByIdAsync(int id);
        Task<int> AddAsync(CourseRequest request);
        Task UpdateAsync(int id, CourseRequest request);
        Task DeleteAsync(int id);
    }
}
