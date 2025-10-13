using AutoMapper;
using CompensationService.Entities;
using CompensationService.Models;
using CompensationService.Repositories.Abstract;
using CompensationService.Services.Interfaces;

namespace CompensationService.Services
{
    public class CompensationsService : ICompensationService
    {
        private readonly ICompensationRepository _repository;
        private readonly IMapper _mapper;

        public CompensationsService(ICompensationRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<CompensationResponse> CreateAsync(CompensationRequest request)
        {
            var entity = _mapper.Map<Compensation>(request);
            entity.Description = entity.Description;
            entity.CreatedAt = DateTime.Now;

            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();

            return _mapper.Map<CompensationResponse>(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return false;

            _repository.Delete(entity);
            await _repository.SaveChangesAsync();
            return true;
        }

        public async Task<List<CompensationResponse>> GetAllAsync()
        {
            var data = await _repository.GetAllAsync();
            return _mapper.Map<List<CompensationResponse>>(data);
        }

        public async Task<CompensationResponse?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<CompensationResponse>(entity);
        }

        public async Task<CompensationResponse?> UpdateAsync(int id, CompensationRequest request)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return null;

            entity.Description = entity.Description;
            entity.UpdatedAt = DateTime.Now;

            _repository.Update(entity);
            await _repository.SaveChangesAsync();

            return _mapper.Map<CompensationResponse>(entity);
        }
    }
}
