using AutoMapper;
using InventoryUnit.Entities;
using InventoryUnit.Models;
using InventoryUnit.Repositories.Abstract;
using InventoryUnit.Repositories.Concrete;
using InventoryUnit.Services.Abstract;

namespace InventoryUnit.Services.Concrete
{
    public class InventoryUnitsService : IInventoryUnitService
    {
        private readonly IInventoryUnitRepository _repository;
        private readonly IMapper _mapper;

        public InventoryUnitsService(IInventoryUnitRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<InventoryUnitRepository>> GetAllAsync()
        {
            var units = await _repository.GetAllAsync();
            return _mapper.Map<List<InventoryUnitRepository>>(units);
        }

        public async Task<InventoryUnitRepository?> GetByIdAsync(int id)
        {
            var unit = await _repository.GetByIdAsync(id);
            return unit == null ? null : _mapper.Map<InventoryUnitRepository>(unit);
        }

        public async Task AddAsync(InventoryUnitRequest request)
        {
            var entity = _mapper.Map<InventoryUnits>(request);
            await _repository.AddAsync(entity);
        }

        public async Task<bool> UpdateAsync(int id, InventoryUnitRequest request)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return false;

            _mapper.Map(request, entity);
            await _repository.UpdateAsync(entity);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return false;

            await _repository.DeleteAsync(id);
            return true;
        }
    }
}
