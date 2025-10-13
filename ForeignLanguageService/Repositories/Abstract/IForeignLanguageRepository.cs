using ForeignLanguageService.Entities;


namespace ForeignLanguageService.Repositories.Abstract
{
    public interface IForeignLanguageRepository
    {
        Task<List<ForeignLanguage>> GetAllAsync();
        Task<ForeignLanguage?> GetByIdAsync(int id);
        Task AddAsync(ForeignLanguage entity);
        Task UpdateAsync(ForeignLanguage entity);
        Task DeleteAsync(int id);
    }
}
