using PersonWorkScheduleService.DTOs;

namespace PersonWorkScheduleService.Services.Interfaces
{
    public interface IWorkScheduleService
    {
        Task<List<WorkScheduleResponse>> GetAllAsync();
        Task<WorkScheduleResponse?> GetByIdAsync(int id);
        Task<WorkScheduleResponse> CreateAsync(WorkScheduleRequest request);
        Task<bool> DeleteAsync(int id);
        Task<List<WorkScheduleResponse>> GetByPersonelIdAsync(int personelId);
    }
}
