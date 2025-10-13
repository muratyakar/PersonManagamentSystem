using WorkScheduleService.Models;

namespace WorkScheduleService.Services.Interfaces
{
    public interface IWorkScheduleService
    {
        Task<List<WorkScheduleResponse>> GetAllAsync();
        Task<List<WorkScheduleResponse>> GetAllAsync(WorkScheduleQueryRequest request);
        Task<WorkScheduleResponse?> GetByIdAsync(int id);
        Task AddAsync(WorkScheduleRequest request);
        Task UpdateAsync(int id, WorkScheduleRequest request);
        Task DeleteAsync(int id);
    }
}
