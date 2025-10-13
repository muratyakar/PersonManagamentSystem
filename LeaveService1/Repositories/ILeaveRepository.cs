using LeaveService.Entities;

namespace LeaveService.Repositories
{
    public interface ILeaveRepository
    {
        Task<IEnumerable<Leave>> GetByPersonelIdAsync(int personelId);
        Task<Leave?> GetLeaveByIdAsync(string id);
        Task<IEnumerable<Leave>> GetAllAsync();
        Task<List<Leave>> GetPaginatedLeavesAsync(int skip, int take);
        Task<int> GetTotalLeaveCountAsync();
        Task<bool> DeleteLeaveAsync(string id);
        Task<int> DeleteLeavesByPersonelIdAsync(int personelId);
    }
}

