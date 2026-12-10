using System.Linq.Expressions;
using GymManagementSystem.Data.Entities;

namespace GymManagementSystem.Web.Repositories.Interfaces
{
    public interface IPlanRepository : IGenericRepository<Plan>
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync(Expression<Func<Plan, bool>> predicate = null, CancellationToken ct = default);
        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdatePlanAsync(CancellationToken ct = default);
    }
}