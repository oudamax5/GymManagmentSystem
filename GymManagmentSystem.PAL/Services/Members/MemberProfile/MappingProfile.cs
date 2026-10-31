

using AutoMapper;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.PLL.Services.Members.ViewModels;
using GymManagmentSystem.PLL.Services.MemberShip.ViewModels;
using GymManagmentSystem.PLL.Services.Sessions.ViewModel;

namespace GymManagmentSystem.PLL.Services.Members.MemberProfile;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        MemberProfile();
        SessionProfile();
        MemberShipProfile();
    }
    private void MemberProfile()
    {

        CreateMap<Member, MemberViewModels>()
             .ForMember(desc => desc.Gender, opt => opt.MapFrom(scr => scr.Gender.ToString()));
        CreateMap<Member, MemberDetailsViewModels>()
            .ForMember(desc => desc.Address, opt => opt.MapFrom(scr => $"{scr.Address.BuildingNumber} - {scr.Address.City} - {scr.Address.Street}"))
            .ForMember(desc => desc.Gender, opt => opt.MapFrom(scr => scr.Gender.ToString()))
            .ForMember(desc => desc.DateOfBirth, opt => opt.MapFrom(scr => scr.DateOfBirth.ToString("d/M/yyyy")));

        CreateMap<HealthRecord, HealthRecordViewModel>().ReverseMap();
        CreateMap<Member, MemberToUpdateViewModel>()
            .ForMember(desc => desc.BuildingNumber, opt => opt.MapFrom(scr => scr.Address.BuildingNumber))
            .ForMember(desc => desc.City, opt => opt.MapFrom(scr => scr.Address.City))
            .ForMember(desc => desc.Street, opt => opt.MapFrom(scr => scr.Address.Street));
        CreateMap<MemberToUpdateViewModel, Member>()
            .ForMember(desc => desc.Name, opt => opt.Ignore())
            .ForMember(desc => desc.Phone, opt => opt.Ignore())
            .AfterMap((scr, desc) =>
            {
                desc.Address.BuildingNumber = scr.BuildingNumber;
                desc.Address.City = scr.City;
                desc.Address.Street = scr.Street;
            });
        CreateMap<CreateMemberViewModel, Member>()
            .ForMember(desc => desc.Address, opt => opt.MapFrom(scr => new Address()
            {
                BuildingNumber = scr.BuildingNumber,
                City = scr.City,
                Street = scr.Street,
            }))
            .ForMember(desc => desc.HealthRecord, opt => opt.MapFrom(scr => scr.HealthRecordViewModel));

    }
    private void SessionProfile()
    {
        CreateMap<Session, SessionsViewModel>()
            .ForMember(desc => desc.CategoryName, opt => opt.MapFrom(scr => scr.Category.CategoryName))
            .ForMember(desc => desc.TrainerName, opt => opt.MapFrom(scr => scr.Trainer.Name));
        CreateMap<Trainer, TrainerSelectedViewModels>();
        CreateMap<Category, CategorySelectedViewModels>();
        CreateMap<CreateSessionViewModel, Session>();
            
    }
    private void MemberShipProfile()
    {
        CreateMap<CreateMemberShipViewModel, DAL.Models.MemberShip>();

        CreateMap<DAL.Models.MemberShip, MemberShipForMemberShipViewModel>()
            .ForMember(desc => desc.MemberName, opt => opt.MapFrom(scr => scr.Member.Name))
            .ForMember(desc => desc.PlanName, opt => opt.MapFrom(scr => scr.Plan.Name))
            .ForMember(desc => desc.StartDate, opt => opt.MapFrom(scr => scr.CreatedAt));

        CreateMap<DAL.Models.MemberShip, MemberShipViewModel>()
           .ForMember(desc => desc.MemberName, opt => opt.MapFrom(scr => scr.Member.Name))
           .ForMember(desc => desc.PlanName, opt => opt.MapFrom(scr => scr.Plan.Name))
           .ForMember(desc => desc.StartDate, opt => opt.MapFrom(scr => scr.CreatedAt));

        CreateMap<Member, MemberSelectListViewModel>();
        CreateMap<Plan, PlanSelestListViewModel>();
        CreateMap<Session, UpdateSessionViewModel>().ReverseMap();
    }
}



