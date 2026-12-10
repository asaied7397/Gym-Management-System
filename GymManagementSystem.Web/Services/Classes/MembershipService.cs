using AutoMapper;
using GymManagementSystem.Web.Repositories.Interfaces;
using GymManagementSystem.Web.Services.Interfaces;
using GymManagementSystem.Web.ViewModels;

namespace GymManagementSystem.Web.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;
        public MembershipService(IMembershipRepository membershipRepository, IMapper mapper)
        {
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MembershipsViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GetAllMembershipsWithMemberAndPlanAsync(ct: ct);
            return _mapper.Map<IEnumerable<MembershipsViewModel>>(memberships);
        }
    }
}