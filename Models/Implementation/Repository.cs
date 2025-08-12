using ExpenseBudgetTracker.Server.Data;
using ExpenseBudgetTracker.Server.Models.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ExpenseBudgetTracker.Server.Models.Implementation
{
    public class Repository<T> : IGeneric<T> where T : class
    {
        protected readonly ApplicationDbContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            // Try to find by Id property first
            var entity = await _dbSet.FindAsync(id);
            if (entity != null) return entity;

            // If not found, try to find by other common ID properties
            var idProperty = typeof(T).GetProperty("CategoryId");
            if (idProperty != null)
            {
                var parameter = Expression.Parameter(typeof(T), "x");
                var property = Expression.Property(parameter, idProperty);
                var constant = Expression.Constant(id);
                var equal = Expression.Equal(property, constant);
                var lambda = Expression.Lambda<Func<T, bool>>(equal, parameter);

                return await _dbSet.FirstOrDefaultAsync(lambda);
            }

            return null;
        }

        public async Task<int> UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            return await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity == null) return 0;
            
            _dbSet.Remove(entity);
            return await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<T>> GetAllAsync(params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet.AsNoTracking();
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
            return await query.ToListAsync();
        }

        public async Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet.AsNoTracking();
            
            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            // Try to find by Id property first
            var idProperty = typeof(T).GetProperty("Id");
            if (idProperty != null)
            {
                var parameter = Expression.Parameter(typeof(T), "x");
                var property = Expression.Property(parameter, idProperty);
                var constant = Expression.Constant(id);
                var equal = Expression.Equal(property, constant);
                var lambda = Expression.Lambda<Func<T, bool>>(equal, parameter);

                return await query.FirstOrDefaultAsync(lambda);
            }

            // Try CategoryId if Id not found
            var categoryIdProperty = typeof(T).GetProperty("CategoryId");
            if (categoryIdProperty != null)
            {
                var parameter = Expression.Parameter(typeof(T), "x");
                var property = Expression.Property(parameter, categoryIdProperty);
                var constant = Expression.Constant(id);
                var equal = Expression.Equal(property, constant);
                var lambda = Expression.Lambda<Func<T, bool>>(equal, parameter);

                return await query.FirstOrDefaultAsync(lambda);
            }

            return null;
        }
    }
}
