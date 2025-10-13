using ForeignLanguageService.Models;

namespace ForeignLanguageService.Services.Abstract
{
    public interface IForeignLanguageService
    {
        Task<List<ForeignLanguageResponse>> GetAllAsync();
        Task<ForeignLanguageResponse?> GetByIdAsync(int id);
        Task AddAsync(ForeignLanguageRequest request);
        Task UpdateAsync(int id, ForeignLanguageRequest request);
        Task DeleteAsync(int id);
    }
}
