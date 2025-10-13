using EducationService.Entities;

namespace EducationService.Services.Abstract
{
    public interface IEducationService
    {
        Task<List<Education>> GetAllAsync();
        Task<Education> GetByIdAsync(int id);
        Task<Education> CreateAsync(Education entity);
        Task<bool> UpdateAsync(int id, Education entity);
        Task<bool> DeleteAsync(int id);


        Task<List<Education>> GetByPersonelIdAsync(int personelId);
        Task<List<Education>> GetBySeviyeAsync(int seviye);
        Task<List<Education>> GetActiveAsync();
    }
}
