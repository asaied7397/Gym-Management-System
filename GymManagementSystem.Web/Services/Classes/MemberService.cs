using AutoMapper;
using GymManagementSystem.Data.Entities;
using GymManagementSystem.Web.Repositories.Interfaces;
using GymManagementSystem.Web.ViewModels;

namespace GymManagementSystem.Web.Services.Interfaces
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IAttachmentService _attachmentService;
        private readonly IMapper _mapper;
        private const string ProfilePicturesFolder = "ProfilePictures";

        public MemberService(IMemberRepository memberRepository, IMembershipRepository membershipRepository, IAttachmentService attachmentService, IMapper mapper)
        {
            _memberRepository = memberRepository;
            _membershipRepository = membershipRepository;
            _attachmentService = attachmentService;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MemberCardViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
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
            if (isMailDuplicate > 0)
            {
                return false;
            }
            var isPhoneDuplicate = await _memberRepository.AnyAsync(m => m.Phone == newMember.Phone, ct);
            if (isPhoneDuplicate > 0)
            {
                return false;
            }
            await using var profilePictureStream = newMember.ProfilePicture?.OpenReadStream();
            if (profilePictureStream == null)
            {
                return false;
            }
            var profilePictureUrl = await _attachmentService.UploadFileAsync(profilePictureStream, newMember.ProfilePicture?.FileName ?? string.Empty, ProfilePicturesFolder, ct);
            if (string.IsNullOrEmpty(profilePictureUrl))
            {
                return false;
            }

            var member = _mapper.Map<Member>(newMember);
            member.Photo = profilePictureUrl;
            var result = await _memberRepository.AddAsync(member, ct);
            if (result <= 0)
            {
                _attachmentService.DeleteFile(profilePictureUrl, ProfilePicturesFolder);
                return false;
            }
            return result > 0;
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetFirstOrDefaultAsync(m => m.Id == id, false, ct);
            if (member == null)
            {
                return null;
            }
            return _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updatedMember, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetFirstOrDefaultAsync(m => m.Id == id, true, ct);
            if (member == null)
            {
                return false;
            }
            var isMailDuplicate = await _memberRepository.AnyAsync(m => m.Email == updatedMember.Email && m.Id != id, ct);
            if (isMailDuplicate > 0)
            {
                return false;
            }

            var isPhoneDuplicate = await _memberRepository.AnyAsync(m => m.Phone == updatedMember.Phone && m.Id != id, ct);
            if (isPhoneDuplicate > 0)
            {
                return false;
            }
            _mapper.Map(updatedMember, member);
            var result = await _memberRepository.UpdateAsync(member, ct);
            return result > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetFirstOrDefaultAsync(m => m.Id == id, true, ct);
            if (member == null)
            {
                return false;
            }
            var hasActiveMemberships = await _membershipRepository.AnyAsync(m => m.MemberId == id && m.EndDate > DateTime.Now, ct) > 0;
            if (hasActiveMemberships)
            {
                return false;
            }
            var result = await _memberRepository.DeleteAsync(member, ct);
            if (result > 0 && !string.IsNullOrEmpty(member.Photo))
            {
                _attachmentService.DeleteFile(member.Photo, ProfilePicturesFolder);
            }
            return result > 0;
        }

        public async Task<string?> GetMemberProfilePictureAsync(int id, CancellationToken ct = default)
        {
            var memberPhoto = await _memberRepository.GetMemberProfilePictureAsync(id, ct);
            if (memberPhoto == null)
            {
                return null;
            }
            return memberPhoto;
        }
    }
}