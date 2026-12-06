using GymManagementSystem.Data.Context;
using GymManagementSystem.Data.Entities;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Web.Repositories.Interfaces;
using System.Linq.Expressions;
using GymManagementSystem.Web.ViewModels;

namespace GymManagementSystem.Web.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _context;

        public MemberRepository(GymDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync(
            CancellationToken ct = default)
        {
            return await _context.Members
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<Member?> GetMemberWithMembershipsAsync(
            int id,
            CancellationToken ct = default)
        {
            var now = DateTime.Now;

            return await _context.Members
                .AsNoTracking()
                .Include(m => m.Memberships
                    .OrderBy(ms => ms.EndDate <= now ? 2 :
                                   ms.StartDate > now ? 1 : 0)
                    .ThenBy(ms => ms.EndDate <= now
                        ? DateTime.MinValue
                        : ms.StartDate)
                    .ThenByDescending(ms => ms.EndDate)
                    .Take(1))
                .ThenInclude(ms => ms.Plan)
                .FirstOrDefaultAsync(m => m.Id == id, ct);
        }

        public async Task<bool> CreateMemberAsync(Member member, CancellationToken ct = default)
        {
            _context.Members.Add(member);
            return await _context.SaveChangesAsync(ct) > 0;
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
            return await _context.Members.AnyAsync(predicate, ct);
        }

        public async Task<Member?> GetFirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            return await (tracking ? _context.Members.FirstOrDefaultAsync(predicate, ct) : _context.Members.AsNoTracking().FirstOrDefaultAsync(predicate, ct));
        }

        public async Task<bool> UpdateMemberAsync(CancellationToken ct = default)
        {
            return await _context.SaveChangesAsync(ct) > 0;
        }

        public async Task<bool> DeleteMemberAsync(Member member, CancellationToken ct = default)
        {
            _context.Members.Remove(member);
            return await _context.SaveChangesAsync(ct) > 0;
        }
    }
}