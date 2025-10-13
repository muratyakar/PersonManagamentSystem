using ForeignLanguageService.Data;
using ForeignLanguageService.Entities;
using ForeignLanguageService.Repositories.Abstract;
using Microsoft.EntityFrameworkCore;

namespace ForeignLanguageService.Repositories
{
    public class ForeignLanguageRepository : IForeignLanguageRepository
    {
        private readonly AppDbContext _context;

        public ForeignLanguageRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(ForeignLanguage entity)
        {
            entity.CreatedAt = DateTime.Now;
            _context.ForeignLanguages.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var item = await GetByIdAsync(id);
            if (item is not null)
            {
                item.Deleted = true;
                item.UpdatedAt = DateTime.Now;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<ForeignLanguage>> GetAllAsync()
        {
            return await _context.ForeignLanguages
                .Where(x => !x.Deleted)
                .OrderBy(x => x.Order)
                .ToListAsync();
        }

        public async Task<ForeignLanguage?> GetByIdAsync(int id)
        {
            return await _context.ForeignLanguages
                .FirstOrDefaultAsync(x => x.Id == id && !x.Deleted);
        }

        public async Task UpdateAsync(ForeignLanguage entity)
        {
            entity.UpdatedAt = DateTime.Now;
            _context.ForeignLanguages.Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}
