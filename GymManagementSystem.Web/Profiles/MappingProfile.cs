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
        MapMemberToUpdateMemberViewModel();
        MapUpdateMemberViewModelToMember();
        MapTrainerToTrainerViewModel();
        MapTrainerToTrainerDetailsViewModel();
        MapCreateTrainerViewModelToTrainer();
        MapTrainerToUpdateTrainerViewModel();
        MapUpdateTrainerViewModelToTrainer();
        MapTrainerToDeleteTrainerViewModel();
        MapMembershipToMembershipsViewModel();
        MapMemberToMemberSelectListViewModel();
        MapPlanToPlanSelectListViewModel();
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

    private void MapMemberToUpdateMemberViewModel()
    {
        CreateMap<Member, UpdateMemberViewModel>()
            .ForMember(
                dest => dest.BuildingNumber,
                opt => opt.MapFrom(src => src.Address.BuildingNumber)
            )
            .ForMember(
                dest => dest.Street,
                opt => opt.MapFrom(src => src.Address.Street)
            )
            .ForMember(
                dest => dest.City,
                opt => opt.MapFrom(src => src.Address.City)
            );
    }

    private void MapUpdateMemberViewModelToMember()
    {
        CreateMap<UpdateMemberViewModel, Member>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Name, opt => opt.Ignore())
            .AfterMap((src, dest) =>
            {
                dest.Address.BuildingNumber = src.BuildingNumber;
                dest.Address.Street = src.Street;
                dest.Address.City = src.City;
                dest.UpdatedAt = DateTime.Now;
            });
    }

    private void MapTrainerToTrainerViewModel()
    {
        CreateMap<Trainer, TrainerViewModel>()
            .ForMember(
                dest => dest.Specialties,
                opt => opt.MapFrom(src => src.Specialties.ToString())
            )
            .ForMember(
                dest => dest.Address,
                opt => opt.MapFrom(src =>
                    $"{src.Address.BuildingNumber} - " +
                    $"{src.Address.Street} - " +
                    $"{src.Address.City}")
            );
    }

    private void MapTrainerToTrainerDetailsViewModel()
    {
        CreateMap<Trainer, TrainerDetailsViewModel>()
            .ForMember(
                dest => dest.Gender,
                opt => opt.MapFrom(src => src.Gender.ToString())
            )
            .ForMember(
                dest => dest.Specialties,
                opt => opt.MapFrom(src => src.Specialties.ToString())
            )
            .ForMember(
                dest => dest.DateOfBirth,
                opt => opt.MapFrom(
                    src => src.DateOfBirth.ToString("yyyy-MM-dd")
                )
            )
            .ForMember(
                dest => dest.Address,
                opt => opt.MapFrom(src =>
                    $"{src.Address.BuildingNumber} - " +
                    $"{src.Address.Street} - " +
                    $"{src.Address.City}")
            );
    }

    private void MapCreateTrainerViewModelToTrainer()
    {
        CreateMap<CreateTrainerViewModel, Trainer>()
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

    private void MapTrainerToUpdateTrainerViewModel()
    {
        CreateMap<Trainer, UpdateTrainerViewModel>()
            .ForMember(
                dest => dest.BuildingNumber,
                opt => opt.MapFrom(src => src.Address.BuildingNumber)
            )
            .ForMember(
                dest => dest.Street,
                opt => opt.MapFrom(src => src.Address.Street)
            )
            .ForMember(
                dest => dest.City,
                opt => opt.MapFrom(src => src.Address.City)
            );
    }

    private void MapUpdateTrainerViewModelToTrainer()
    {
        CreateMap<UpdateTrainerViewModel, Trainer>()
            .ForMember(
                dest => dest.Id,
                opt => opt.Ignore()
            )
            .ForMember(
                dest => dest.Name,
                opt => opt.Ignore()
            )
            .AfterMap((src, dest) =>
            {
                dest.Address.BuildingNumber = src.BuildingNumber;
                dest.Address.Street = src.Street;
                dest.Address.City = src.City;
            });
    }

    private void MapTrainerToDeleteTrainerViewModel()
    {
        CreateMap<Trainer, DeleteTrainerViewModel>()
            .ForMember(
                dest => dest.Specialties,
                opt => opt.MapFrom(src => src.Specialties.ToString())
            )
            .ForMember(
                dest => dest.HasSessions,
                opt => opt.Ignore()
            );
    }

    private void MapMembershipToMembershipsViewModel()
    {
        CreateMap<Membership, MembershipsViewModel>()
            .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
            .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
    }

    private void MapMemberToMemberSelectListViewModel()
    {
        CreateMap<Member, MemberSelectListViewModel>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name));
    }

    private void MapPlanToPlanSelectListViewModel()
    {
        CreateMap<Plan, PlanSelectListViewModel>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name));
    }


}