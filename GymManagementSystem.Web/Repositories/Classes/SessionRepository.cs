using GymManagementSystem.Data.Context;
using GymManagementSystem.Data.Entities;
using GymManagementSystem.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Web.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext _context;
        public SessionRepository(GymDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Session>> GetAllSessionsWithTrainerAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            return await _context.Sessions
                .AsNoTracking()
                .Include(s => s.Trainer)
                .OrderBy(s => s.StartDate > now ? 0 : s.EndDate > now ? 1 : 2)
                .ThenBy(s => s.StartDate)
                .ToListAsync(ct);
        }

        public async Task<Session?> GetSessionWithTrainerAsync(int id, CancellationToken ct = default)
        {
            return await _context.Sessions
                .AsNoTracking()
                .Include(s => s.Trainer)
                .FirstOrDefaultAsync(s => s.Id == id, ct);
        }
    }
}