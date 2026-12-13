using GymManagementSystem.Data.Entities;
using GymManagementSystem.Web.ViewModels;

namespace GymManagementSystem.Web.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionCardViewModel>> GetAllSessionsAsync(CancellationToken ct = default);
        Task<IEnumerable<TrainerSelectListViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default);
        Task<bool> CreateSessionAsync(CreateSessionViewModel newSession, CancellationToken ct = default);
        Task<SessionCardViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default);
        Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel updatedSession, CancellationToken ct = default);
        Task<SessionCardViewModel?> GetSessionToDeleteAsync(int id, CancellationToken ct = default);
        Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default);
    }
}