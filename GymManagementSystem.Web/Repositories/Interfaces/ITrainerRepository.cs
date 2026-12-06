using System.Linq.Expressions;
using GymManagementSystem.Data.Entities;
using GymManagementSystem.Web.ViewModels;

namespace GymManagementSystem.Web.Repositories.Interfaces
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken ct = default);
        Task<Trainer?> GetTrainerByIdAsync(int id, CancellationToken ct = default);
        Task<bool> CreateTrainerAsync(Trainer trainer, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default);
        Task<Trainer?> GetFirstOrDefaultAsync(Expression<Func<Trainer, bool>> predicate, bool tracking = false, CancellationToken ct = default);
        Task<bool> UpdateTrainerAsync(Trainer trainer, CancellationToken ct = default);
        Task<bool> DeleteTrainerAsync(Trainer trainer, CancellationToken ct = default);
    }
}