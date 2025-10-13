using SmsService.Models;

namespace SmsService.Services.Interfaces
{
    public interface ISmsService
    {
        Task<List<SmsResponse>> GetAllAsync();
        Task<SmsResponse?> GetByIdAsync(int id);
        Task AddAsync(SmsRequest request);
        Task UpdateAsync(int id, SmsRequest request);
        Task DeleteAsync(int id);
    }
}
