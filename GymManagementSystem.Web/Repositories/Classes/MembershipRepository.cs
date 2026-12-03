using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Data.Context;
using GymManagementSystem.Data.Entities;
using GymManagementSystem.Web.Repositories.Interfaces;

namespace GymManagementSystem.Web.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _context;
        public MembershipRepository(GymDbContext context)
        {
            _context = context;
        }

        public async Task<bool> AnyActiveMembershipAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default)
        {
            return await _context.Memberships.AnyAsync(predicate, ct);
        }
    }
}