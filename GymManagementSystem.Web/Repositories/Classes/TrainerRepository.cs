using GymManagementSystem.Data.Context;
using GymManagementSystem.Data.Entities;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Web.Repositories.Interfaces;
using System.Linq.Expressions;
using GymManagementSystem.Web.ViewModels;

namespace GymManagementSystem.Web.Repositories.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext _context;

        public TrainerRepository(GymDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Trainer>> GetAllTrainersAsync(
            CancellationToken ct = default)
        {
            return await _context.Trainers
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<Trainer?> GetTrainerByIdAsync(
            int id,
            CancellationToken ct = default)
        {
            return await _context.Trainers
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id, ct);
        }

        // public async Task<Member?> GetMemberWithMembershipAsync(
        //     int id,
        //     CancellationToken ct = default)
        // {
        //     var now = DateTime.Now;

        //     return await _context.Members
        //         .AsNoTracking()
        //         .Include(m => m.Memberships
        //             .OrderBy(ms => ms.EndDate <= now ? 2 :
        //                            ms.StartDate > now ? 1 : 0)
        //             .ThenBy(ms => ms.EndDate <= now
        //                 ? DateTime.MinValue
        //                 : ms.StartDate)
        //             .ThenByDescending(ms => ms.EndDate)
        //             .Take(1))
        //         .ThenInclude(ms => ms.Plan)
        //         .FirstOrDefaultAsync(m => m.Id == id, ct);
        // }

        public async Task<bool> CreateTrainerAsync(Trainer trainer, CancellationToken ct = default)
        {
            _context.Trainers.Add(trainer);
            return await _context.SaveChangesAsync(ct) > 0;
        }

        public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default)
        {
            return await _context.Trainers.AnyAsync(predicate, ct);
        }

        public async Task<Trainer?> GetFirstOrDefaultAsync(Expression<Func<Trainer, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            return await (tracking ? _context.Trainers.FirstOrDefaultAsync(predicate, ct) : _context.Trainers.AsNoTracking().FirstOrDefaultAsync(predicate, ct));
        }

        public async Task<bool> UpdateTrainerAsync(Trainer trainer, CancellationToken ct = default)
        {
            _context.Trainers.Update(trainer);
            return await _context.SaveChangesAsync(ct) > 0;
        }

        public async Task<bool> DeleteTrainerAsync(Trainer trainer, CancellationToken ct = default)
        {
            _context.Trainers.Remove(trainer);
            return await _context.SaveChangesAsync(ct) > 0;
        }
    }
}