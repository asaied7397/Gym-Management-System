using GymManagementSystem.Data.Context;
using GymManagementSystem.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Data.Entities;

namespace GymManagementSystem.Web.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _context;

        public PlanRepository(GymDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default)
        {
            return await _context.Plans.AsNoTracking().ToListAsync(ct);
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