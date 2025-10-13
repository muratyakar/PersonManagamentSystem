using AutoMapper;
using ExpenseService.Data;
using ExpenseService.Entities;
using ExpenseService.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseService.Services
{
    public class ExpensesService : IExpenseService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ExpensesService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ExpenseResponse> CreateAsync(ExpenseRequest request)
        {
            var expense = _mapper.Map<Expense>(request);
            expense.CreatedAt = DateTime.Now;
            _context.Expenses.Add(expense);
            await _context.SaveChangesAsync();

            return _mapper.Map<ExpenseResponse>(expense);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var expense = await _context.Expenses.FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);
            if (expense == null)
                return false;

            expense.IsDeleted = true;
            _context.Expenses.Update(expense);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<ExpenseResponse>> GetAllAsync()
        {
            var expenses = await _context.Expenses
                .Where(e => !e.IsDeleted)
                .ToListAsync();

            return _mapper.Map<List<ExpenseResponse>>(expenses);
        }

        public async Task<ExpenseResponse?> GetByIdAsync(int id)
        {
            var expense = await _context.Expenses
                .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);

            return expense == null ? null : _mapper.Map<ExpenseResponse?>(expense);
        }

        public async Task<List<ExpenseResponse>> GetByPersonelIdAsync(int personelId)
        {
            var expenses = await _context.Expenses
                .Where(e => e.PersonelId ==  personelId && !e.IsDeleted)
                .ToListAsync();

            return _mapper.Map<List<ExpenseResponse>>(expenses);
        }

        public async Task<ExpenseResponse?> UpdateAsync(int id, ExpenseRequest request)
        {
            var expense = await _context.Expenses.FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);
            if(expense == null) 
                return null;

            _mapper.Map(request, expense);
            expense.UpdatedAt = DateTime.Now;

            _context.Expenses.Update(expense);
            await _context.SaveChangesAsync();

            return _mapper.Map<ExpenseResponse>(expense);
        }
    }
}
