using LeaveEntitlementService.Data;
using Microsoft.EntityFrameworkCore;

namespace LeaveEntitlementService.Services.Abstract
{
    public abstract class LeaveBaseService<T> where T : class
    {
        protected readonly DbContext _context;
        protected readonly DbSet<T> _dbSet;

        protected LeaveBaseService(DbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public virtual async Task<List<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public virtual async Task<T?> GetByIdAsync(Guid id)
        {
            return await _dbSet.FindAsync(id);
        }

        public virtual async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity != null) return false;

            var deletedProperty = typeof(T).GetProperty("Deleted");
            if (deletedProperty != null)
            {
                deletedProperty.SetValue(entity, true);
            }

            var degTProperty = typeof(T).GetProperty("DegT");
            if (degTProperty != null)
            {
                degTProperty.SetValue(entity, DateTime.Now);
            }

            var degKProperty = typeof(T).GetProperty("DegK");
            if (degKProperty != null)
            {
                degKProperty.SetValue(entity, "system");
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
