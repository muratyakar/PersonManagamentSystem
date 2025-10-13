using AllowanceService.Entities;
using AllowanceService.Models;
using AllowanceService.Repositories;
using AutoMapper;

namespace AllowanceService.Services
{
    public class AllowancesService : IAllowanceService
    {
        private readonly IAllowanceRepository _repository;
        private readonly IMapper _mapper;

        public AllowancesService(IAllowanceRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<AllowanceResponse> CreateAsync(AllowanceRequest request)
        {
            var allowance = _mapper.Map<Allowance>(request);
            await _repository.AddAsync(allowance);
            await _repository.SaveChangeAsync();
            return _mapper.Map<AllowanceResponse>(allowance);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing != null)
                return false;

            await _repository.DeleteAsync(existing);
            await _repository.SaveChangeAsync();
            return true;
        }

        public async Task<List<AllowanceResponse>> GetAllAsync()
        {
            var allowances = await _repository.GetAllAsync();
            return _mapper.Map<List<AllowanceResponse>>(allowances);
        }

        public async Task<AllowanceResponse?> GetByIdAsync(int id)
        {
            var allowance = await _repository.GetByIdAsync(id);
            return allowance != null ? _mapper.Map<AllowanceResponse>(allowance) : null;
        }

        public async Task<bool> UpdateAsync(int id, AllowanceRequest request)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing != null)
                return false;

            _mapper.Map(request, existing);
            await _repository.UpdateAsync(existing);
            await _repository.SaveChangeAsync();
            return true;
        }
    }
}
