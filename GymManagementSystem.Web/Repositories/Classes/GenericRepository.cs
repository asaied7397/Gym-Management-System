using GymManagementSystem.Data.Context;
using GymManagementSystem.Data.Entities;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Web.Repositories.Interfaces;
using System.Linq.Expressions;

namespace GymManagementSystem.Web.Repositories.Classes
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly GymDbContext _context;
        private readonly DbSet<T> _dbSet;
        public GenericRepository(GymDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }
        public async Task<int> AddAsync(T entity, CancellationToken ct = default)
        {
            await _dbSet.AddAsync(entity, ct);
            return await _context.SaveChangesAsync(ct);
        }

        public async Task<int> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbSet.AnyAsync(predicate, ct) ? 1 : 0;
        }

        public async Task<int> DeleteAsync(T entity, CancellationToken ct = default)
        {
            _dbSet.Remove(entity);
            return await _context.SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbSet.AsNoTracking().ToListAsync(ct);
        }

        public async Task<T?> GetFirstOrDefaultAsync(Expression<Func<T, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<T> query = tracking ? _dbSet.AsTracking() : _dbSet.AsNoTracking();
            return await query.FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<int> UpdateAsync(T entity, CancellationToken ct = default)
        {
            if (_context.Entry(entity).State == EntityState.Detached)
            {
                _dbSet.Update(entity);
            }
            return await _context.SaveChangesAsync(ct);
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<T> query = _dbSet;
            if (predicate is not null)
            {
                query = query.Where(predicate);
            }
            return await query.CountAsync(ct);
        }
    }
}