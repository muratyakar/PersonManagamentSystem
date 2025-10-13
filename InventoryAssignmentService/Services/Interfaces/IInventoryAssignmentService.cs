using InventoryAssignmentService.DTOs;

namespace InventoryAssignmentService.Services.Interfaces
{
    public interface IInventoryAssignmentService
    {
        Task<List<InventoryAssignmentDto>> GetAllAsync();
        Task<InventoryAssignmentDto?> GetByIdAsync(int id);
        Task AddAsync(InventoryAssignmentCreateDto dto);
        Task UpdateAsync(int id, InventoryAssignmentCreateDto dto);
        Task DeleteAsync(int id);
    }
}
