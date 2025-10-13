using LeaveEntitlementService.Models;

namespace LeaveEntitlementService.Services.Abstract
{
    public interface ILeaveEntitlementService
    {
        Task<LeaveEntitlementResponse> CreateAsync(LeaveEntitlementRequest request);


        Task<LeaveEntitlementResponse?> GetNextEntitlementAsync(int personId);
        Task<List<LeaveEntitlementResponse>> GetHistoryByPersonIdAsync(int personId);
        Task<List<LeaveEntitlementResponse>> GetUpcomingEntitlementsAsync(int days);
        Task<List<LeaveEntitlementResponse>> FilterByDateRangeAsync(DateTime start, DateTime end);
        Task<bool> ApproveEntitlementAsync(Guid id);
        Task<bool> RejectEntitlementAsync(Guid id);
        Task<LeaveEntitlementStatsResponse> GetSummaryStatsAsync();
        Task<LeaveEntitlementUsedResponse> GetUsedEntitlementsByPersonAsync(int personId);
    }
}
