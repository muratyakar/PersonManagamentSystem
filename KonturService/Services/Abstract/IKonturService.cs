using KonturService.Models;

namespace KonturService.Services.Abstract
{
    public interface IKonturService
    {
        Task<List<KonturResponse>> GetAllAsync();
        Task<KonturResponse?> GetByIdAsync(int id);
        Task<int> AddAsync(KonturRequest request);
        Task UpdateAsync(int id, KonturRequest request);
        Task DeleteAsync(int id);
    }
}
