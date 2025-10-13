using AutoMapper;
using ForeignLanguageService.Entities;
using ForeignLanguageService.Models;
using ForeignLanguageService.Repositories.Abstract;
using ForeignLanguageService.Services.Abstract;

namespace ForeignLanguageService.Services
{
    public class ForeignLanguagesService : IForeignLanguageService
    {
        private readonly IForeignLanguageRepository _repository;
        private readonly IMapper _mapper;

        public ForeignLanguagesService(IForeignLanguageRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task AddAsync(ForeignLanguageRequest request)
        {
            var entity = _mapper.Map<ForeignLanguage>(request);
            entity.Description = request.Description;
            await _repository.AddAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<List<ForeignLanguageResponse>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return _mapper.Map<List<ForeignLanguageResponse>>(entities);
        }

        public async Task<ForeignLanguageResponse?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return _mapper.Map<ForeignLanguageResponse?>(entity);
        }

        public async Task UpdateAsync(int id, ForeignLanguageRequest request)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing is null) return;

            _mapper.Map(request, existing);
            existing.Description = existing.Description;
            await _repository.UpdateAsync(existing);
        }
    }
}
