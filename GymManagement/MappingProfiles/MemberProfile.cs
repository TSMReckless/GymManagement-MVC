using AutoMapper;
using GymManagement.Models;
using GymManagement.ViewModels.MemberViewModels;

namespace GymManagement.MappingProfiles;

public class MemberProfile : Profile
{
    public MemberProfile()
    {
        CreateMap<Member, MemberViewModel>()
            .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()));

        // PlanName / status / dates are filled in MemberService
        CreateMap<Member, MemberDetailsViewModel>()
            .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()))
            .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth.ToShortDateString()))
            .ForMember(d => d.Address, o => o.MapFrom(s =>
                $"{s.Address.BuildingNumber} - {s.Address.Street} - {s.Address.City}"))
            .ForMember(d => d.PlanName, o => o.Ignore())
            .ForMember(d => d.MembershipStatus, o => o.Ignore())
            .ForMember(d => d.MembershipStartDate, o => o.Ignore())
            .ForMember(d => d.MembershipEndDate, o => o.Ignore());

        CreateMap<Member, UpdateMemberViewModel>()
            .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNumber))
            .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
            .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));

        CreateMap<CreateMemberViewModel, Member>()
            .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth!.Value))
            .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender!.Value))
            .ForMember(d => d.Address, o => o.MapFrom(s => new Address
            {
                BuildingNumber = s.BuildingNumber,
                Street = s.Street,
                City = s.City
            }))
            .ForMember(d => d.Photo, o => o.Ignore());

        // Map onto the existing entity: keep the name, write the address fields in place
        CreateMap<UpdateMemberViewModel, Member>()
            .ForMember(d => d.Name, o => o.Ignore())
            .ForMember(d => d.Address, o => o.Ignore())
            .AfterMap((s, d) =>
            {
                d.Address.BuildingNumber = s.BuildingNumber;
                d.Address.Street = s.Street;
                d.Address.City = s.City;
            });
    }
}
