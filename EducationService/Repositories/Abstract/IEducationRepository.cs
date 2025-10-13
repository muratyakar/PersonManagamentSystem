using EducationService.Entities;

namespace EducationService.Repositories.Abstract
{
    public interface IEducationRepository : IGenericRepository<Education>
    {
        Task<List<Education>> GetByPersonelIdAsync(int personelId);
        Task<List<Education>> GetBySeviyeAsync(int seviye);
        Task<List<Education>> GetActiveAsync();
    }
}
