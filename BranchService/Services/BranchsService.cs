using AutoMapper;
using BranchService.Entities;
using BranchService.Models;
using BranchService.Repositories.Interfaces;
using BranchService.Services.Interfaces;

namespace BranchService.Services
{
    public class BranchsService : IBranchService
    {
        private readonly IBranchRepository _repository;
        private readonly IMapper _mapper;

        public BranchsService(IBranchRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task AddAsync(BranchRequest request)
        {
            var entity = _mapper.Map<Branch>(request);
            entity.CreatedAt = DateTime.Now;
            await _repository.AddAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<List<BranchResponse>> GetAllAsync()
        {
            var branches = await _repository.GetAllAsync();
            return _mapper.Map<List<BranchResponse>>(branches);
        }

        public async Task<BranchResponse?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<BranchResponse>(entity);
        }

        public async Task UpdateAsync(int id, BranchRequest request)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return;

            entity.BranchName = request.BranchName;
            entity.CompanyId = request.CompanyId;
            entity.UpdatedAt = DateTime.Now;

            await _repository.UpdateAsync(entity);
        }
    }
}
