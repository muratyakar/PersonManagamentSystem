using LeaveService.Data;
using LeaveService.Entities;
using Microsoft.EntityFrameworkCore;

namespace LeaveService.Repositories
{
    public class LeaveRepository : ILeaveRepository
    {
        protected readonly LeaveDbContext _context;

        public LeaveRepository(LeaveDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Leave>> GetAllAsync()
        {
            return await _context.Leaves.ToListAsync();
        }

        public async Task<IEnumerable<Leave>> GetByPersonelIdAsync(int personelId)
        {
            return await _context.Leaves
                .Where(l => l.PersonelInd == personelId && l.Deleted != true)
                .ToListAsync();
        }

        public async Task<Leave?> GetLeaveByIdAsync(int id)
        {
            return await _context.Leaves
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<List<Leave>> GetPaginatedLeavesAsync(int skip, int take)
        {
            Console.WriteLine($"Repository: Skip={skip}, Take={take}");
            
           
            var totalCount = await _context.Leaves.CountAsync();
            Console.WriteLine($"Repository: Total records in database: {totalCount}");
            
            var leaves = await _context.Leaves
                         .OrderBy(l => l.Id)
                         .Skip(skip)
                         .Take(take)
                         .ToListAsync();
                         
            Console.WriteLine($"Repository: Retrieved {leaves.Count} leaves");
            
            
            if (leaves.Any())
            {
                var firstIds = leaves.Take(5).Select(l => l.Id).ToList();
                Console.WriteLine($"Repository: First 5 IDs: {string.Join(", ", firstIds)}");
            }
            
            return leaves;
        }

        public async Task<int> GetTotalLeaveCountAsync()
        {
            return await _context.Leaves.CountAsync();
        }

        public async Task<bool> DeleteLeaveAsync(int id)
        {
            var leave = await _context.Leaves.FindAsync(id);
            if (leave == null)
                return false;

            _context.Leaves.Remove(leave);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> DeleteLeavesByPersonelIdAsync(int personelId)
        {
            var leavesToDelete = await _context.Leaves
                .Where(l => l.PersonelInd == personelId)
                .ToListAsync();

            if (!leavesToDelete.Any())
                return 0;

            _context.Leaves.RemoveRange(leavesToDelete);
            await _context.SaveChangesAsync();
            return leavesToDelete.Count;
        }
    }
}
