using AutoMapper;
using GymManagementSystem.Data.ComplexTypes;
using GymManagementSystem.Data.Entities;
using GymManagementSystem.Data.Enums;
using GymManagementSystem.Web.ViewModels;

namespace GymManagementSystem.Web.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        MapMemberToMemberDetails();
        MapMemberToMemberCard();
        MapPlanToPlanCard();
        MapPlanToPlanUpdate();
        MapCreateMemberViewModelToMember();
    }

    private void MapMemberToMemberCard()
    {
        CreateMap<Member, MemberCardViewModel>()
            .ForMember(
                dest => dest.Gender,
                opt => opt.MapFrom(src => src.Gender.ToString())
            );
    }

    private void MapMemberToMemberDetails()
    {
        CreateMap<Member, MemberDetailsViewModel>()
            .ForMember(
                dest => dest.Gender,
                opt => opt.MapFrom(src => src.Gender.ToString())
            )
            .ForMember(
                dest => dest.Address,
                opt => opt.MapFrom(src =>
                    $"{src.Address.BuildingNumber}-" +
                    $"{src.Address.Street}-" +
                    $"{src.Address.City}")
            )
            .ForMember(
                dest => dest.DateOfBirth,
                opt => opt.MapFrom(src => src.DateOfBirth.ToString("yyyy-MM-dd"))
            )
            .ForMember(
                dest => dest.MembershipStartDate,
                opt => opt.MapFrom(src => src.Memberships.FirstOrDefault() != null ? src.Memberships.First().StartDate.ToString("yyyy-MM-dd") : string.Empty)
            )
            .ForMember(
                dest => dest.MembershipEndDate,
                opt => opt.MapFrom(src => src.Memberships.FirstOrDefault() != null ? src.Memberships.First().EndDate.ToString("yyyy-MM-dd") : string.Empty)
            )
            .ForMember(
                dest => dest.MembershipStatus,
                opt => opt.MapFrom(src => src.Memberships.FirstOrDefault() != null ? src.Memberships.First().Status.ToString() : string.Empty)
            )
            .ForMember(
                dest => dest.PlanName,
                opt => opt.MapFrom(src => src.Memberships.FirstOrDefault() != null ? src.Memberships.First().Plan.Name : string.Empty)
            );
    }

    private void MapPlanToPlanCard()
    {
        CreateMap<Plan, PlanCardViewModel>()
            .ForMember(
                dest => dest.IsLocked,
                opt => opt.Ignore()
            );
    }

    private void MapPlanToPlanUpdate()
    {
        CreateMap<Plan, UpdatePlanViewModel>()
            .ForMember(
                dest => dest.PlanName,
                opt => opt.MapFrom(src => src.Name)
            );
    }

    private void MapCreateMemberViewModelToMember()
    {
        CreateMap<CreateMemberViewModel, Member>()
            .ForMember(
                dest => dest.Address,
                opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                })
            );
    }


}