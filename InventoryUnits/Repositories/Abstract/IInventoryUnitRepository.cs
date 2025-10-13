using InventoryUnit.Entities;

namespace InventoryUnit.Repositories.Abstract
{
    public interface IInventoryUnitRepository
    {
        Task<List<InventoryUnits>> GetAllAsync();
        Task<InventoryUnits?> GetByIdAsync(int id);
        Task AddAsync(InventoryUnits unit);
        Task UpdateAsync(InventoryUnits unit);
        Task DeleteAsync(int id);
    }
}
