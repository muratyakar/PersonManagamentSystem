using DriverLicenseService.Entities;

namespace DriverLicenseService.Services.Abstract
{
    public interface IDriverLicenseService
    {
        Task<IEnumerable<DriverLicense>> GetAllAsync();
        Task<DriverLicense?> GetByIdAsync(int id);
        Task<IEnumerable<DriverLicense>> GetByPersonIdAsync(int personId);
        Task<DriverLicense> CreateAsync(DriverLicense entity);
        Task<bool> UpdateAsync(int id, DriverLicense entity);
        Task<bool> DeleteAsync(int id);
    }
}
