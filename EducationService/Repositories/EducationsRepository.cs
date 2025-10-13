using EducationService.Data;
using EducationService.Entities;
using EducationService.Repositories.Abstract;
using Microsoft.EntityFrameworkCore;

namespace EducationService.Repositories
{
    public class EducationsRepository : GenericsRepository<Education>, IEducationRepository
    {
        public EducationsRepository(EducationDbContext context) : base(context) { }

        public async Task<List<Education>> GetActiveAsync()
        {
            return await _dbSet.Where(e => e.Durumu == 1 && !e.Deleted).ToListAsync();
        }

        public async Task<List<Education>> GetByPersonelIdAsync(int personelId)
        {
            return await _dbSet.Where(e => e.PersonelInd == personelId && !e.Deleted).ToListAsync();
        }

        public async Task<List<Education>> GetBySeviyeAsync(int seviye)
        {
            return await _dbSet.Where(e => e.Seviyesi == seviye && !e.Deleted).ToListAsync();
        }
    }
}
