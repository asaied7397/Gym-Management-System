using GymManagementSystem.Data.Context;
using GymManagementSystem.Data.Entities;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Web.Repositories.Interfaces;
namespace GymManagementSystem.Web.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        private readonly GymDbContext _context;

        public MemberRepository(GymDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<string?> GetMemberProfilePictureAsync(int id, CancellationToken ct = default)
        {
            var memberPhoto = await _context.Members.AsNoTracking().Where(m => m.Id == id).Select(m => m.Photo).FirstOrDefaultAsync(ct);
            return memberPhoto;
        }

        public async Task<Member?> GetMemberWithMembershipsAsync(int id, CancellationToken ct = default)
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
    }
}