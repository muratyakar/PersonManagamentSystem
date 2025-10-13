using BranchService.Models;

namespace BranchService.Services.Interfaces
{
    public interface IBranchService
    {
        Task<List<BranchResponse>> GetAllAsync();
        Task<BranchResponse?> GetByIdAsync(int id);
        Task AddAsync(BranchRequest request);
        Task UpdateAsync(int id, BranchRequest request);
        Task DeleteAsync(int id);
    }
}
