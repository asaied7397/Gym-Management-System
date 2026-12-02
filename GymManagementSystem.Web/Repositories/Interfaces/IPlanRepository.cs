using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Data.Entities;

namespace GymManagementSystem.Web.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default);
        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdatePlanAsync(CancellationToken ct = default);
    }
}