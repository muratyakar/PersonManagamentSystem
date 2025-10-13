using InventoryService.Data;
using InventoryService.Repositories.Abstract;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Repositories.Concrete
{
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        protected readonly InventoryDbContext _context;
        protected readonly DbSet<T> _dbSet;


        public BaseRepository(InventoryDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();  
        }

        public async Task<T> CreateAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity == null) return false;

            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<T>> GetAllAsync() => await _dbSet.ToListAsync();


        public async Task<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);


        public async Task<T> UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }
    }
}
