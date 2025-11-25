using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using ArtMart.Infrastructure.Data;
using ArtMart.Infrastructure.Repositories.Interfaces;

namespace ArtMart.Infrastructure.Repositories.Implementations
{
    public class ArtMartRepository<T> : IArtMartRepository<T> where T : class
    {
        protected readonly ArtMartDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public ArtMartRepository(ArtMartDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _dbSet = _context.Set<T>();
        }

        public virtual async Task<T> AddAsync(T entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            var result = await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public virtual async Task<IReadOnlyList<T>> GetAllAsync(Expression<Func<T, bool>>? predicate = null)
        {
            if (predicate == null)
                return await _dbSet.AsNoTracking().ToListAsync();
            
            return await _dbSet.AsNoTracking().Where(predicate).ToListAsync();
        }

        public virtual async Task<T?> GetByIdAsync(Guid id) => 
            await _dbSet.FindAsync(id);

        public virtual async Task<T?> GetAsync(Expression<Func<T, bool>> predicate) =>
            await _dbSet.AsNoTracking().FirstOrDefaultAsync(predicate);

        public virtual async Task<T> UpdateAsync(T entity, Expression<Func<T, bool>>? predicate = null)
        {
            ArgumentNullException.ThrowIfNull(entity);

            if (predicate != null)
            {
                var existingEntity = await _dbSet.FirstOrDefaultAsync(predicate);
                if (existingEntity == null)
                    throw new InvalidOperationException($"{typeof(T).Name} not found with the given predicate");
                
                _context.Entry(existingEntity).CurrentValues.SetValues(entity);
                await _context.SaveChangesAsync();
                return existingEntity;
            }
            
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return entity;
        }

        public virtual async Task DeleteAsync(Guid id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public virtual async Task DeleteAsync(Expression<Func<T, bool>> predicate)
        {
            var entities = await _dbSet.Where(predicate).ToListAsync();
            if (entities.Count > 0)
            {
                _dbSet.RemoveRange(entities);
                await _context.SaveChangesAsync();
            }
        }

        public virtual async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate) =>
            await _dbSet.AnyAsync(predicate);

        public virtual async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null) =>
            predicate == null 
                ? await _dbSet.CountAsync() 
                : await _dbSet.CountAsync(predicate);
    }
}