using AutoMapper;
using GymManagementSystem.Data.Entities;
using GymManagementSystem.Web.Repositories.Interfaces;
using GymManagementSystem.Web.Services.Interfaces;
using GymManagementSystem.Web.ViewModels;

namespace GymManagementSystem.Web.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanRepository _planRepository;
        private readonly IMapper _mapper;
        public MembershipService(IMembershipRepository membershipRepository, IMemberRepository memberRepository, IPlanRepository planRepository, IMapper mapper)
        {
            _membershipRepository = membershipRepository;
            _memberRepository = memberRepository;
            _planRepository = planRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<MembershipsViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GetAllMembershipsWithMemberAndPlanAsync(ct: ct);
            return _mapper.Map<IEnumerable<MembershipsViewModel>>(memberships);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllPlansAsync(p => p.IsActive, ct);
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel newMembership, CancellationToken ct = default)
        {
            var member = await _memberRepository.AnyAsync(m => m.Id == newMembership.MemberId, ct);
            if (member <= 0)
            {
                return false;
            }

            var plan = await _planRepository.GetPlanByIdAsync(newMembership.PlanId, ct);
            if (plan == null || !plan.IsActive)
            {
                return false;
            }

            var startDate = newMembership.StartDate > DateTime.Now.Date ? newMembership.StartDate : DateTime.Now.Date;
            if (startDate < DateTime.Now.Date)
            {
                return false;
            }

            var latestEndDate = await _membershipRepository.GetLatestMembershipEndDateAsync(newMembership.MemberId, DateTime.Now.Date, ct);
            if (latestEndDate.HasValue && latestEndDate.Value > startDate)
            {
                startDate = latestEndDate.Value.AddDays(1);
            }

            var membership = new Membership
            {
                MemberId = newMembership.MemberId,
                PlanId = newMembership.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays - 1),
                CreatedAt = DateTime.Now,
            };
            var result = await _membershipRepository.AddAsync(membership, ct);
            return result > 0;
        }


        public async Task<bool> CancelMembershipAsync(int membershipId, CancellationToken ct = default)
        {
            var membership = await _membershipRepository.GetFirstOrDefaultAsync(m => m.Id == membershipId, true, ct);
            if (membership == null)
            {
                return false;
            }
            if (membership.EndDate <= DateTime.Now)
            {
                return false;
            }
            if (membership.StartDate > DateTime.Now)
            {
                return await _membershipRepository.DeleteAsync(membership, ct) > 0;
            }

            membership.EndDate = DateTime.Now.Date;
            membership.UpdatedAt = DateTime.Now;

            var result = await _membershipRepository.UpdateAsync(membership, ct);

            return result > 0;
        }
    }
}