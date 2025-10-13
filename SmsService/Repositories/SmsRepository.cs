using Microsoft.EntityFrameworkCore;
using SmsService.Data;
using SmsService.Entities;
using SmsService.Repositories.Interfaces;

namespace SmsService.Repositories
{
    public class SmsRepository : ISmsRepository
    {
        private readonly AppDbContext _context;

        public SmsRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Sms entity)
        {
            await _context.Smss.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var sms = await _context.Smss.FindAsync(id);
            if (sms != null)
            {
                sms.Deleted = true;
                _context.Smss.Remove(sms);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Sms>> GetAllAsync()
        {
            return await _context.Smss
                .Where(x => !x.Deleted)
                .ToListAsync();
        }

        public async Task<Sms?> GetByIdAsync(int id)
        {
            return await _context.Smss
                .FirstOrDefaultAsync(x => x.Id == id && !x.Deleted);

        }

        public async Task UpdateAsync(Sms entity)
        {
            _context.Smss.Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}
