using SmsApprovalService.Models;

namespace SmsApprovalService.Services.Interfaces
{
    public interface ISmsApprovalService
    {
        Task<List<SmsApprovalResponse>> GetAllAsync();
        Task<SmsApprovalResponse?> GetByIdAsync(int id);
        Task AddAsync(SmsApprovalRequest request);
        Task UpdateAsync(int id, SmsApprovalRequest request);
        Task DeleteAsync(int id);
    }
}
