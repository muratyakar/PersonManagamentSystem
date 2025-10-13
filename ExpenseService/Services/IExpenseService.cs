using ExpenseService.Models;

namespace ExpenseService.Services
{
    public interface IExpenseService
    {
        Task<List<ExpenseResponse>> GetAllAsync();
        Task<ExpenseResponse?> GetByIdAsync(int id);
        Task<List<ExpenseResponse>> GetByPersonelIdAsync(int personelId);
        Task<ExpenseResponse> CreateAsync(ExpenseRequest request);
        Task<bool> DeleteAsync(int id);
        Task<ExpenseResponse?> UpdateAsync(int id, ExpenseRequest request);
    }
}
