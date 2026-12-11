using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Data.Context;
using GymManagementSystem.Data.Entities;
using GymManagementSystem.Web.Repositories.Interfaces;

namespace GymManagementSystem.Web.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository
    {
        private readonly GymDbContext _context;
        public MembershipRepository(GymDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership, bool>> predicate = null, CancellationToken ct = default)
        {
            var query = _context.Memberships.AsNoTracking().Include(m => m.Member).Include(m => m.Plan).AsQueryable();
            if (predicate != null)
            {
                query = query.Where(predicate);
            }
            return await query.OrderBy(m => m.StartDate).ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestMembershipEndDateAsync(int memberId, DateTime? today, CancellationToken ct = default)
        {
            return await _context.Memberships
                .AsNoTracking()
                .Where(m => m.MemberId == memberId && m.EndDate >= (today ?? DateTime.Now.Date))
                .MaxAsync(m => (DateTime?)m.EndDate, ct);
        }
    }
}