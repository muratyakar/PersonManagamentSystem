using ExpenseReceiptService.Models.Requests;
using ExpenseReceiptService.Models.Responses;

namespace ExpenseReceiptService.Services.Interfaces
{
    public interface IExpenseReceiptService
    {
        Task<List<ExpenseReceiptResponse>> GetAllAsync();
        Task<ExpenseReceiptResponse?> GetByIdAsync(int id);
        Task AddAsync(ExpenseReceiptRequest request);
        Task UpdateAsync(int id, ExpenseReceiptRequest request);
        Task DeleteAsync(int id);
    }
}
