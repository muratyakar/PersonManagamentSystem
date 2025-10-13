using AutoMapper;
using ExpenseReceiptService.Entities;
using ExpenseReceiptService.Models.Requests;
using ExpenseReceiptService.Models.Responses;
using ExpenseReceiptService.Repositories.Interfaces;
using ExpenseReceiptService.Services.Interfaces;

namespace ExpenseReceiptService.Services
{
    public class ExpenseReceiptsService : IExpenseReceiptService
    {
        private readonly IExpenseReceiptRepository _repository;
        private readonly IMapper _mapper;

        public ExpenseReceiptsService(IExpenseReceiptRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task AddAsync(ExpenseReceiptRequest request)
        {
            var receipt = _mapper.Map<ExpenseReceipt>(request);
            receipt.CreatedAt = DateTime.Now;
            await _repository.AddAsync(receipt);
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return;

            existing.IsDeleted = true;
            existing.UpdatedAt = DateTime.Now;
            await _repository.DeleteAsync(existing);
        }

        public async Task<List<ExpenseReceiptResponse>> GetAllAsync()
        {
            var receipts = await _repository.GetAllAsync();
            return _mapper.Map<List<ExpenseReceiptResponse>>(receipts);
        }

        public async Task<ExpenseReceiptResponse?> GetByIdAsync(int id)
        {
            var receipt = await _repository.GetByIdAsync(id);
            return receipt == null ? null : _mapper.Map<ExpenseReceiptResponse>(receipt);
        }

        public async Task UpdateAsync(int id, ExpenseReceiptRequest request)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return;

            _mapper.Map(request, existing);
            existing.UpdatedAt = DateTime.Now;
            await _repository.UpdateAsync(existing);
        }
    }
}
