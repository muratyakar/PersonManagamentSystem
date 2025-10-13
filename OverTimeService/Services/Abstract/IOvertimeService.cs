using OvertimeService.DTOs;
using OvertimeService.Models;

namespace OvertimeService.Services.Abstract
{
    public interface IOvertimeService
    {
        Task<List<OvertimeResponse>> GetAllAsync();
        Task<OvertimeResponse?> GetByIdAsync(int id);
        Task<List<OvertimeResponse>> GetByPersonelIdAsync(int personelId);
        Task<OvertimeResponse> CreateAsync(OvertimeRequest request);
        Task<bool> DeleteAsync(int id);

        Task<List<OvertimeResponse>> GetPendingApprovalsAsync();
        Task<OvertimeSummaryResponse> GetPersonelSummaryAsync(int personelId);
    }
}
