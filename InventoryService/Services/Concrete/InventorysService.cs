using AutoMapper;
using InventoryService.Entities;
using InventoryService.Models.Requests;
using InventoryService.Models.Responses;
using InventoryService.Repositories.Abstract;
using InventoryService.Services.Abstract;

namespace InventoryService.Services.Concrete
{
    public class InventorysService : IInventoryService
    {
        private readonly IInventoryRepository _inventoryRepository;
        private readonly IMapper _mapper;

        public InventorysService(IInventoryRepository inventoryRepository, IMapper mapper)
        {
            _inventoryRepository = inventoryRepository;
            _mapper = mapper;
        }

        public async Task<InventoryResponse> CreateAsync(InventoryCreateRequest request)
        {
            var entity = _mapper.Map<Inventory>(request);
            var created = await _inventoryRepository.CreateAsync(entity);
            return _mapper.Map<InventoryResponse>(created);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _inventoryRepository.DeleteAsync(id);
        }

        public async Task<List<InventoryResponse>> GetAllAsync()
        {
            var entities = await _inventoryRepository.GetAllAsync();
            return _mapper.Map<List<InventoryResponse>>(entities);
        }

        public async Task<InventoryResponse?> GetByIdAsync(int id)
        {
            var entity = await _inventoryRepository.GetByIdAsync(id);
            return _mapper.Map<InventoryResponse?>(entity);
        }

        public async Task<bool> UpdateAsync(int id, InventoryCreateRequest request)
        {
            var entity = await _inventoryRepository.GetByIdAsync(id);
            if (entity == null) throw new Exception("Inventory not found");

            _mapper.Map(request, entity);
            var updated = await _inventoryRepository.UpdateAsync(entity);
            return true;
        }
    }
}
