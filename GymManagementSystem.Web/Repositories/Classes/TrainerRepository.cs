using GymManagementSystem.Data.Context;
using GymManagementSystem.Data.Entities;
using GymManagementSystem.Web.Repositories.Interfaces;

namespace GymManagementSystem.Web.Repositories.Classes
{
    public class TrainerRepository
        : GenericRepository<Trainer>, ITrainerRepository
    {
        public TrainerRepository(GymDbContext context) : base(context)
        {
        }
    }
}