using LogsService.Models;

namespace LogsService.Services
{
    public interface ILoginLogService
    {
        Task<List<LoginLogResponse>> GetAllAsync();
        Task<LoginLogResponse?> GetByIdAsync(int id);
        Task AddAsync(LoginLogRequest request);
        Task UpdateAsync(int id, LoginLogRequest request);
        Task DeleteAsync(int id);
    }
}
