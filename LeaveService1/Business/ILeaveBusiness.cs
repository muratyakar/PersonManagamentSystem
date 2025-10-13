using LeaveService.Entities;
using LeaveService.Models;

namespace LeaveService.Business
{
    public interface ILeaveBusiness
    {
        Task<IEnumerable<LeaveResponse>> GetAllAsync();
        Task<LeaveResponse?> GetLeaveByIdAsync(string id);
        Task<IEnumerable<LeaveResponse>> GetLeavesByPersonelIdAsync(int personelId);
        Task<List<LeaveResponse>> GetPagedLeavesAsync(int page, int pageSize);
        Task<int> GetTotalCountAsync();
        Task<bool> DeleteLeaveAsync(string id);
        Task<int> DeleteLeavesByPersonelIdAsync(int personelId);
    }
}
