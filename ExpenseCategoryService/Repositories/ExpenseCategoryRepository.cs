using ExpenseCategoryService.Data;
using ExpenseCategoryService.Entities;
using ExpenseCategoryService.Repositories.Interfaces;

namespace ExpenseCategoryService.Repositories
{
    public class ExpenseCategoryRepository : BaseRepository<ExpenseCategory>, IExpenseCategoryRepository
    {
        public ExpenseCategoryRepository(AppDbContext context) : base(context)
        {
        }
    }
}
