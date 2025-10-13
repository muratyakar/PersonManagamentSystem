using InventoryUnit.Data;
using InventoryUnit.Entities;
using InventoryUnit.Repositories.Abstract;
using Microsoft.EntityFrameworkCore;

namespace InventoryUnit.Repositories.Concrete
{
    public class InventoryUnitRepository : IInventoryUnitRepository
    {
        private readonly AppDbContext _context;

        public InventoryUnitRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<InventoryUnits>> GetAllAsync() =>
             await _context.InventoryUnits.ToListAsync();

        public async Task<InventoryUnits?> GetByIdAsync(int id) =>
            await _context.InventoryUnits.FindAsync(id);

        public async Task AddAsync(InventoryUnits unit)
        {
            await _context.InventoryUnits.AddAsync(unit);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(InventoryUnits unit)
        {
            _context.InventoryUnits.Update(unit);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.InventoryUnits.FindAsync(id);
            if (entity != null)
            {
                _context.InventoryUnits.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
