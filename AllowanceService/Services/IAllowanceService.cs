using AllowanceService.Models;

namespace AllowanceService.Services
{
    public interface IAllowanceService
    {
        Task<List<AllowanceResponse>> GetAllAsync();
        Task<AllowanceResponse?> GetByIdAsync(int  id);
        Task<AllowanceResponse> CreateAsync(AllowanceRequest request);
        Task<bool> UpdateAsync(int id, AllowanceRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
