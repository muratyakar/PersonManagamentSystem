using FcmTokenService.Entities;

namespace FcmTokenService.Repositories
{
    public interface IFcmTokenRepository
    {
        Task<List<FcmToken>> GetAllAsync();
        Task<FcmToken?> GetByIdAsync(int id);
        Task<List<FcmToken>> GetByPersonelIdAsync(int personelId);
        Task AddAsync(FcmToken token);
        Task UpdateAsync(FcmToken token);
        Task DeleteAsync(int id);
    }
}
