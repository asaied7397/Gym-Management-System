using AutoMapper;
using GymManagementSystem.Data.Entities;
using GymManagementSystem.Web.Repositories.Interfaces;
using GymManagementSystem.Web.ViewModels;

namespace GymManagementSystem.Web.Services.Interfaces
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository, IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MemberCardViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMembersAsync(ct);
            return _mapper.Map<IEnumerable<MemberCardViewModel>>(members);
        }

        public async Task<MemberDetailsViewModel?> GetMemberWithMembershipsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetMemberWithMembershipsAsync(id, ct);
            if (member == null)
            {
                return null;
            }

            return _mapper.Map<MemberDetailsViewModel>(member);
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel newMember, CancellationToken ct = default)
        {
            var isOldEnough = newMember.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now.AddYears(-16));
            if (!isOldEnough)
            {
                return false;
            }

            var isMailDuplicate = await _memberRepository.AnyAsync(m => m.Email == newMember.Email, ct);
            if (isMailDuplicate)
            {
                return false;
            }

            var isPhoneDuplicate = await _memberRepository.AnyAsync(m => m.Phone == newMember.Phone, ct);
            if (isPhoneDuplicate)
            {
                return false;
            }

            var member = _mapper.Map<Member>(newMember);
            var result = await _memberRepository.CreateMemberAsync(member, ct);
            return result;
        }
    }
}