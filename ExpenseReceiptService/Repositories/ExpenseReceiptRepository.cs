using ExpenseReceiptService.Data;
using ExpenseReceiptService.Entities;
using ExpenseReceiptService.Repositories.Interfaces;

namespace ExpenseReceiptService.Repositories
{
    public class ExpenseReceiptRepository : BaseRepository<ExpenseReceipt>, IExpenseReceiptRepository
    {
        public ExpenseReceiptRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
