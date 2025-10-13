using InventoryService.Models.Requests;
using InventoryService.Models.Responses;

namespace InventoryService.Services.Abstract
{
    public interface IInventoryService
    {
        Task<List<InventoryResponse>> GetAllAsync();
        Task<InventoryResponse?> GetByIdAsync(int id);
        Task<InventoryResponse> CreateAsync(InventoryCreateRequest request);
        Task<bool> UpdateAsync(int id, InventoryCreateRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
