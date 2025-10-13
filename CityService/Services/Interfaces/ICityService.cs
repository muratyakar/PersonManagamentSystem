using CityService.Models;

namespace CityService.Services.Interfaces
{
    public interface ICityService
    {
        Task<List<CityResponse>> GetAllAsync();
        Task<CityResponse?> GetByIdAsync(int id);
        Task AddAsync(CityRequest request);
        Task UpdateAsync(int id, CityRequest request);
        Task DeleteAsync(int id);
    }
}
