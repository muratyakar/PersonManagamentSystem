using FcmTokenService.Models;

namespace FcmTokenService.Services
{
    public interface IFcmTokenService
    {
        Task<List<FcmTokenResponse>> GetAllAsync();
        Task<FcmTokenResponse?> GetByIdAsync(int id);
        Task<List<FcmTokenResponse>> GetPersonelIdAsync(int personelId);
        Task<FcmTokenResponse> CreateAsync(FcmTokenRequest request);
        string Create(FcmTokenRequest request);
        Task<bool> UpdateAsync(int id, FcmTokenRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
