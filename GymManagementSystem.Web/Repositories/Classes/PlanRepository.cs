using GymManagementSystem.Data.Context;
using GymManagementSystem.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Data.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Web.Repositories.Classes
{
    public class PlanRepository : GenericRepository<Plan>, IPlanRepository
    {
        private readonly GymDbContext _context;

        public PlanRepository(GymDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Plan>> GetAllPlansAsync(Expression<Func<Plan, bool>> predicate = null, CancellationToken ct = default)
        {
            return await _context.Plans.AsNoTracking().Where(predicate ?? (p => true)).ToListAsync(ct);
        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await _context.Plans.FindAsync([id], ct);
        }

        public async Task<int> UpdatePlanAsync(CancellationToken ct = default)
        {
            try
            {
                return await _context.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}