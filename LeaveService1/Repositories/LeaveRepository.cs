using LeaveService.Data;
using LeaveService.Entities;
using MongoDB.Driver;

namespace LeaveService.Repositories
{
    public class LeaveRepository : ILeaveRepository
    {
        private readonly LeaveDbContext _context;
        private readonly IMongoCollection<Leave> _leaves;

        public LeaveRepository(LeaveDbContext context)
        {
            _context = context;
            _leaves = _context.Leaves;
        }

        public async Task<IEnumerable<Leave>> GetAllAsync()
        {
            return await _leaves.Find(_ => true).ToListAsync();
        }

        public async Task<IEnumerable<Leave>> GetByPersonelIdAsync(int personelId)
        {
            return await _leaves.Find(l => l.PersonelInd == personelId && l.Deleted != true).ToListAsync();
        }

        public async Task<Leave?> GetLeaveByIdAsync(string id)
        {
            return await _leaves.Find(l => l.Id == id).FirstOrDefaultAsync();
        }

        public async Task<List<Leave>> GetPaginatedLeavesAsync(int skip, int take)
        {
            var leaves = await _leaves.Find(_ => true)
                .SortBy(l => l.Id)
                .Skip(skip)
                .Limit(take)
                .ToListAsync();
            return leaves;
        }

        public async Task<int> GetTotalLeaveCountAsync()
        {
            return (int)await _leaves.CountDocumentsAsync(_ => true);
        }

        public async Task<bool> DeleteLeaveAsync(string id)
        {
            var result = await _leaves.DeleteOneAsync(l => l.Id == id);
            return result.DeletedCount > 0;
        }

        public async Task<int> DeleteLeavesByPersonelIdAsync(int personelId)
        {
            var result = await _leaves.DeleteManyAsync(l => l.PersonelInd == personelId);
            return (int)result.DeletedCount;
        }
    }
}

