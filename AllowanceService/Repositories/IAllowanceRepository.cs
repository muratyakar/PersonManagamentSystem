using AllowanceService.Entities;

namespace AllowanceService.Repositories
{
    public interface IAllowanceRepository
    {
        Task<List<Allowance>> GetAllAsync();
        Task<Allowance?> GetByIdAsync(int id);
        Task AddAsync(Allowance allowance);
        Task UpdateAsync(Allowance allowance);
        Task DeleteAsync(Allowance allowance);
        Task SaveChangeAsync();
    }
}
