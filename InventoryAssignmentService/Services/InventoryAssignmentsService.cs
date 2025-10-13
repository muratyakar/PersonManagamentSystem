using AutoMapper;
using InventoryAssignmentService.DTOs;
using InventoryAssignmentService.Entities;
using InventoryAssignmentService.Repositories.Interfaces;
using InventoryAssignmentService.Services.Interfaces;

namespace InventoryAssignmentService.Services
{
    public class InventoryAssignmentsService : IInventoryAssignmentService
    {
        private readonly IGenericRepository<InventoryAssignment> _repository;
        private readonly IMapper _mapper;

        public InventoryAssignmentsService(IGenericRepository<InventoryAssignment> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<InventoryAssignmentDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return _mapper.Map<List<InventoryAssignmentDto>>(entities);
        }

        public async Task<InventoryAssignmentDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return _mapper.Map<InventoryAssignmentDto>(entity);
        }

        public async Task AddAsync(InventoryAssignmentCreateDto dto)
        {
            var entity = _mapper.Map<InventoryAssignment>(dto);
            entity.CreatedDate = DateTime.UtcNow;
            entity.AssignmentCode = Guid.NewGuid();
            await _repository.AddAsync(entity);
        }

        public async Task UpdateAsync(int id, InventoryAssignmentCreateDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return;

            _mapper.Map(dto, existing);
            existing.UpdatedDate = DateTime.UtcNow;
            await _repository.UpdateAsync(existing);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
