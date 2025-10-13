using AutoMapper;
using ManagerUnitService.DTOs;
using ManagerUnitService.Entities;
using ManagerUnitService.Repositories.Interfaces;
using ManagerUnitService.Services.Interfaces;

namespace ManagerUnitService.Services
{
    public class ManagerUnitsService : IManagerUnitService
    {
        private readonly IGenericRepository<ManagerUnit> _repository;
        private readonly IMapper _mapper;

        public ManagerUnitsService(IGenericRepository<ManagerUnit> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<ManagerUnitDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return _mapper.Map<List<ManagerUnitDto>>(entities);
        }

        public async Task<ManagerUnitDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return _mapper.Map<ManagerUnitDto>(entity);
        }

        public async Task AddAsync(ManagerUnitCreateDto dto)
        {
            var entity = _mapper.Map<ManagerUnit>(dto);
            await _repository.AddAsync(entity);
        }

        public async Task UpdateAsync(int id, ManagerUnitCreateDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return;

            _mapper.Map(dto, existing);
            await _repository.UpdateAsync(existing);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
