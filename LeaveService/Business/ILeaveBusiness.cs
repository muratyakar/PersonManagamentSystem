using LeaveService.Entities;
using LeaveService.Models;

namespace LeaveService.Business
{
    public interface ILeaveBusiness
    {
        Task<IEnumerable<LeaveResponse>> GetLeavesByPersonelIdAsync(int personelId);
        Task<LeaveResponse?> GetLeaveByIdAsync(int id);
        Task<IEnumerable<LeaveResponse>> GetAllAsync();
        Task<List<LeaveResponse>> GetPagedLeavesAsync(int page, int pageSize);
        Task<int> GetTotalCountAsync();
        Task<bool> DeleteLeaveAsync(int id);
        Task<int> DeleteLeavesByPersonelIdAsync(int personelId);
    }
}
