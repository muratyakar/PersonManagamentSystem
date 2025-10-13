using ExpenseCategoryService.Models;

namespace ExpenseCategoryService.Services.Interfaces
{
    public interface IExpenseCategoryService
    {
        Task<List<ExpenseCategoryResponse>> GetAllAsync();
        Task<ExpenseCategoryResponse?> GetByIdAsync(int id);
        Task AddAsync(ExpenseCategoryRequest request);
        Task UpdateAsync(int id, ExpenseCategoryRequest request);
        Task DeleteAsync(int id);
    }
}
