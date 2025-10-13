using CompanyService.Data;
using CompanyService.Entities;
using CompanyService.Repositories.Abstract;
using Microsoft.EntityFrameworkCore;

namespace CompanyService.Repositories
{
    public class FirmRepository : GenericRepository<Firm>, IFirmRepository
    {
        public FirmRepository(AppDbContext context) : base(context) { }
       

        public async Task<IEnumerable<Firm>> GetAcceptedFirmAsync()
        {
            return await _dbSet.Where(f => f.Accepted && !f.Deleted).ToListAsync();
        }
    }
}
