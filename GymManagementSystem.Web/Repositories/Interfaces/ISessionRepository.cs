using System.Linq.Expressions;
using GymManagementSystem.Data.Entities;

namespace GymManagementSystem.Web.Repositories.Interfaces;

public interface ISessionRepository
{
    Task<bool> AnyAsync(Expression<Func<Session, bool>> predicate, CancellationToken ct = default);
}