using InventoryService.Data;
using InventoryService.Entities;
using InventoryService.Repositories.Abstract;

namespace InventoryService.Repositories.Concrete
{
    public class InventoryRepository : BaseRepository<Inventory>, IInventoryRepository
    {
        public InventoryRepository(InventoryDbContext context) : base(context)
        {
        }
    }
}
