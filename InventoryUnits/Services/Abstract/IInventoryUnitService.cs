using InventoryUnit.Models;
using InventoryUnit.Repositories.Concrete;

namespace InventoryUnit.Services.Abstract
{
    public interface IInventoryUnitService
    {
        Task<List<InventoryUnitRepository>> GetAllAsync();
        Task<InventoryUnitRepository?> GetByIdAsync(int id);
        Task AddAsync(InventoryUnitRequest request);
        Task<bool> UpdateAsync(int id, InventoryUnitRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
