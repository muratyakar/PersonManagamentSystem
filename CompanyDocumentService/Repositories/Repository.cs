using CompanyDocumentService.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace CompanyDocumentService.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);
       

        public Task DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
            return Task.CompletedTask;
        }

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate) => await _dbSet.Where(predicate).ToListAsync();
       

        public async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();
       

        public async Task<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);
        

        public async Task SaveChangeAsync() => await _context.SaveChangesAsync();
       

        public Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            return Task.CompletedTask;
        }
    }
}