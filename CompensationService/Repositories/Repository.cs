using CompensationService.Data;
using CompensationService.Repositories.Abstract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace CompensationService.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);
        

        public void Delete(T entity) => _dbSet.Remove(entity);
        

        public async Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate) => await _dbSet.Where(predicate).ToListAsync();
        

        public async Task<List<T>> GetAllAsync() => await _dbSet.ToListAsync();
       

        public async Task<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);
       

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
        

        public void Update(T entity) => _dbSet.Update(entity);

    }
}
