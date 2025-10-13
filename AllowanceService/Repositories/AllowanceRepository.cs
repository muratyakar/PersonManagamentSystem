using AllowanceService.Data;
using AllowanceService.Entities;
using Microsoft.EntityFrameworkCore;

namespace AllowanceService.Repositories
{
    public class AllowanceRepository : IAllowanceRepository
    {
        private readonly AppDbContext _context;

        public AllowanceRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Allowance allowance)
        {
            await _context.Allowances.AddAsync(allowance);
        }

        public async Task DeleteAsync(Allowance allowance)
        {
             _context.Allowances.Remove(allowance);
        }

        public async Task<List<Allowance>> GetAllAsync()
        {
            return await _context.Allowances.ToListAsync();
        }

        public async Task<Allowance?> GetByIdAsync(int id)
        {
            return await _context.Allowances.FindAsync(id);
        }

        public async Task SaveChangeAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Allowance allowance)
        {
            _context.Allowances.Update(allowance);
        }
    }
}
