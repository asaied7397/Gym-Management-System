using AutoMapper;
using GymManagementSystem.Web.Repositories.Interfaces;
using GymManagementSystem.Web.ViewModels;

namespace GymManagementSystem.Web.Services.Interfaces
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepo;
        private readonly IMembershipRepository _membershipRepo;
        private readonly IMapper _mapper;

        public PlanService(IPlanRepository planRepo, IMembershipRepository membershipRepo, IMapper mapper)
        {
            _planRepo = planRepo;
            _membershipRepo = membershipRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PlanCardViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepo.GetAllPlansAsync(ct);
            var plansViewModels = _mapper.Map<List<PlanCardViewModel>>(plans);
            var now = DateTime.Now;

            foreach (var plan in plansViewModels)
            {
                plan.IsLocked =
                    await _membershipRepo.AnyActiveMembershipAsync(
                        m => m.PlanId == plan.Id &&
                             m.EndDate > now,
                        ct
                    );
            }

            return plansViewModels;
        }

        public async Task<UpdatePlanViewModel?> GetPlanToEditAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetPlanByIdAsync(id, ct);

            if (plan == null || !plan.IsActive)
            {
                return null;
            }

            var hasActiveMembership = await _membershipRepo.AnyActiveMembershipAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (hasActiveMembership)
            {
                return null;
            }

            return _mapper.Map<UpdatePlanViewModel>(plan);
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatePlanViewModel, CancellationToken ct = default)
        {
            var existingPlan = await _planRepo.GetPlanByIdAsync(id, ct);

            if (existingPlan == null || !existingPlan.IsActive)
            {
                return false;
            }

            var hasActiveMembership = await _membershipRepo.AnyActiveMembershipAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (hasActiveMembership)
            {
                return false;
            }

            existingPlan.Description = updatePlanViewModel.Description;
            existingPlan.DurationDays = updatePlanViewModel.DurationDays;
            existingPlan.Price = updatePlanViewModel.Price;

            var result = await _planRepo.UpdatePlanAsync(ct);
            if (result <= 0)
            {
                return false;
            }

            return result > 0;
        }


        public async Task<bool> TogglePlanStatusAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetPlanByIdAsync(id, ct);

            if (plan == null)
            {
                return false;
            }

            var hasActiveMembership = await _membershipRepo.AnyActiveMembershipAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (hasActiveMembership && plan.IsActive)
            {
                return false;
            }

            plan.IsActive = !plan.IsActive;

            var result = await _planRepo.UpdatePlanAsync(ct);
            return result > 0;
        }
    }
}