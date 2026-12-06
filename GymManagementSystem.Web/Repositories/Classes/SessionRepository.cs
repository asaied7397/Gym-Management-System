using System.Linq.Expressions;
using GymManagementSystem.Data.Context;
using GymManagementSystem.Data.Entities;
using GymManagementSystem.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Web.Repositories;

public class SessionRepository : ISessionRepository
{
    private readonly GymDbContext _context;

    public SessionRepository(GymDbContext context)
    {
        _context = context;
    }

    public async Task<bool> AnyAsync(Expression<Func<Session, bool>> predicate, CancellationToken ct = default)
    {
        return await _context.Sessions.AnyAsync(predicate, ct);
    }
}