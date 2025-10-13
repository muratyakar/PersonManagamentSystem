using SmsService.Entities;

namespace SmsService.Repositories.Interfaces
{
    public interface ISmsRepository
    {
        Task<List<Sms>> GetAllAsync();
        Task<Sms?> GetByIdAsync(int id);
        Task AddAsync(Sms entity);
        Task UpdateAsync(Sms entity);
        Task DeleteAsync(int id);
    }
}
