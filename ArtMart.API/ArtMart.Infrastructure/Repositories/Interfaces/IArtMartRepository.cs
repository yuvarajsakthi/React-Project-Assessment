using System.Linq.Expressions;

namespace ArtMart.Infrastructure.Repositories.Interfaces
{
    public interface IArtMartRepository<T> where T : class
    {
        Task<T> AddAsync(T entity);
        Task<IReadOnlyList<T>> GetAllAsync(Expression<Func<T, bool>>? predicate = null);
        Task<T?> GetByIdAsync(Guid id);
        Task<T?> GetAsync(Expression<Func<T, bool>> predicate);
        Task<T> UpdateAsync(T entity, Expression<Func<T, bool>>? predicate = null);
        Task DeleteAsync(Guid id);
        Task DeleteAsync(Expression<Func<T, bool>> predicate);
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
        Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);
    }
}
