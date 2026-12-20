using System.Linq.Expressions;
using GymManagementSystem.Data.Entities;

namespace GymManagementSystem.Web.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default);
        Task<int> AddAsync(T entity, CancellationToken ct = default);
        Task<T?> GetFirstOrDefaultAsync(Expression<Func<T, bool>> predicate, bool tracking = false, CancellationToken ct = default);
        Task<int> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
        Task<int> UpdateAsync(T entity, CancellationToken ct = default);
        Task<int> DeleteAsync(T entity, CancellationToken ct = default);
        Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default);
    }
}