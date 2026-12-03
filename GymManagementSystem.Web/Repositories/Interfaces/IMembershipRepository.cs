using System.Linq.Expressions;
using GymManagementSystem.Data.Entities;

namespace GymManagementSystem.Web.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyActiveMembershipAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);
    }
}