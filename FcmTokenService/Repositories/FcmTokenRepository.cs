using FcmTokenService.Data;
using FcmTokenService.Entities;
using Microsoft.EntityFrameworkCore;

namespace FcmTokenService.Repositories
{
    public class FcmTokenRepository : IFcmTokenRepository
    {
        private readonly FcmTokenDbContext _context;

        public FcmTokenRepository(FcmTokenDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(FcmToken token)
        {
            token.CreatedAt = DateTime.Now;
            await _context.FcmTokens.AddAsync(token);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var token = await _context.FcmTokens.FindAsync(id);
            if (token != null)
            {
                _context.FcmTokens.Remove(token);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<FcmToken>> GetAllAsync()
        {
            return await _context.FcmTokens.ToListAsync();
        }

        public async Task<FcmToken?> GetByIdAsync(int id)
        {
            return await _context.FcmTokens.FindAsync(id);
        }

        public async Task<List<FcmToken>> GetByPersonelIdAsync(int personelId)
        {
            return await _context.FcmTokens
                .Where(t => t.PersonelId == personelId)
                .ToListAsync();
        }

        public async Task UpdateAsync(FcmToken token)
        {
            _context.FcmTokens.Update(token);
            await _context.SaveChangesAsync();
        }
    }
}
