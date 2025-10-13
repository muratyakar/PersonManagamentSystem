using CompensationService.Models;

namespace CompensationService.Services.Interfaces
{
    public interface ICompensationService
    {
        Task<List<CompensationResponse>> GetAllAsync();
        Task<CompensationResponse?> GetByIdAsync(int id);
        Task<CompensationResponse> CreateAsync(CompensationRequest request);
        Task<CompensationResponse?> UpdateAsync(int id, CompensationRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
