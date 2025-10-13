using LicenseService.Models;

namespace LicenseService.Services.Interfaces
{
    public interface ILicenseService
    {
        Task<List<LicenseResponse>> GetAllAsync();
        Task<LicenseResponse?> GetByIdAsync(int id);
        Task<LicenseResponse> AddAsync(LicenseRequest request);
        Task<bool> UpdateAsync(int id, LicenseRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
