using LeaveDecisionService.Entities;

namespace LeaveDecisionService.Services.Abstract
{
    public interface ILeaveDecisionService
    {
        Task<List<LeaveDecision>> GetAllAsync();
        Task<LeaveDecision?> GetByIdAsync(int id);
        Task<LeaveDecision> CreateAsync(LeaveDecision decision);
        Task<bool> UpdateAsync(int id, LeaveDecision updatedDecision);
        Task<bool> DeleteAsync(int id);


        //Özel Methodlar
        Task<List<LeaveDecision>> GetByPersonIdAsync(int personId);
        Task<List<LeaveDecision>> GetPendingDecisionAsync();
        Task<List<LeaveDecision>> GetApprovedDecisionAsync();
        Task<List<LeaveDecision>> GetRejectedDecisionAsync();
    }
}
