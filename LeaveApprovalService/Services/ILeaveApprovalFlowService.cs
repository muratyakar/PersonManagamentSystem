using LeaveApprovalService.Entities;

namespace LeaveApprovalService.Services
{
    public interface ILeaveApprovalFlowService
    {
        Task<List<LeaveApprovalFlow>> GetAllAsync();
        Task<LeaveApprovalFlow?> GetByIdAsync(int id);
        Task<LeaveApprovalFlow> CreateAsync(LeaveApprovalFlow approvalFlow);
        Task<bool> UpdateAsync(int id, LeaveApprovalFlow updatedFlow);
        Task<bool> DeleteAsync(int id);
    }
}
