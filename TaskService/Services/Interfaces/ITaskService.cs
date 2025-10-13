using TaskService.DTOs;

namespace TaskService.Services.Interfaces
{
    public interface ITaskService
    {
        Task<List<TaskDto>> GetAllAsync();
        Task<TaskDto?> GetByIdAsync(int id);
        Task<int> AddAsync(TaskCreateDto dto);
        Task UpdateAsync(int id, TaskCreateDto dto);
        Task DeleteAsync(int id);
    }
}
