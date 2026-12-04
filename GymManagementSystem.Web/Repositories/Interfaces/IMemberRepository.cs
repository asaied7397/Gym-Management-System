using System.Linq.Expressions;
using GymManagementSystem.Data.Entities;

namespace GymManagementSystem.Web.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);
        Task<Member?> GetMemberWithMembershipsAsync(int id, CancellationToken ct = default);
        Task<bool> CreateMemberAsync(Member member, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default);
    }
}