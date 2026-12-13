using System.Linq.Expressions;
using GymManagementSystem.Data.Entities;
using GymManagementSystem.Web.ViewModels;

namespace GymManagementSystem.Web.Repositories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        Task<Member?> GetMemberWithMembershipsAsync(int id, CancellationToken ct = default);
        Task<string?> GetMemberProfilePictureAsync(int id, CancellationToken ct = default);
    }
}