using AutoMapper;
using ExpenseCategoryService.Entities;
using ExpenseCategoryService.Models;
using ExpenseCategoryService.Repositories.Interfaces;
using ExpenseCategoryService.Services.Interfaces;

namespace ExpenseCategoryService.Services
{
    public class ExpenseCategorysService : IExpenseCategoryService
    {
        private readonly IExpenseCategoryRepository _repository;
        private readonly IMapper _mapper;

        public ExpenseCategorysService(IExpenseCategoryRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task AddAsync(ExpenseCategoryRequest request)
        {
            var entity = _mapper.Map<ExpenseCategory>(request);
            entity.CreatedAt = DateTime.Now;
            await _repository.AddAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return;   

            entity.IsDeleted = true;
            entity.UpdatedAt = DateTime.Now;

            await _repository.DeleteAsync(entity);
        }

        public async Task<List<ExpenseCategoryResponse>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return _mapper.Map<List<ExpenseCategoryResponse>>(entities);
        }

        public async Task<ExpenseCategoryResponse?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<ExpenseCategoryResponse>(entity);
        }

        public async Task UpdateAsync(int id, ExpenseCategoryRequest request)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return;

            existing.CategoryName = request.CategoryName;
            existing.UpdatedAt = DateTime.Now;

            await _repository.UpdateAsync(existing);
            
        }
    }
}
