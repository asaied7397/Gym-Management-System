using GymManagementSystem.Web.ViewModels;

namespace GymManagementSystem.Web.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipsViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
    }
}
