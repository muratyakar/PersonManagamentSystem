using LoginsService.Core.Entities;
using LoginsService.Core.Repositories;
using LoginsService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginsService.Infrastructure.Repositories
{
    public class LoginRepository : ILoginRepository
    {
        private readonly LoginDbContext _context;

        public LoginRepository(LoginDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(LoginRecord loginRecord)
        {
            await _context.Logins.AddAsync(loginRecord);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Logins.FindAsync(id);
            if (entity != null)
            {
                _context.Logins.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<LoginRecord>> GetAllAsync(int top = 1000)
        {
            return await _context.Logins
                .AsNoTracking()
                .Take(top)
                .ToListAsync();
        }

        public async Task<LoginRecord> GetByIdAsync(int id)
        {
            return await _context.Logins.FindAsync(id);
        }

        public async Task UpdateAsync(LoginRecord loginRecord)
        {
            _context.Logins.Update(loginRecord);
            await _context.SaveChangesAsync();
        }
    }
}
