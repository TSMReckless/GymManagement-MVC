using AutoMapper;
using GymManagement.Models;
using GymManagement.ViewModels.MemberViewModels;

namespace GymManagement.MappingProfiles;

// Entity → ViewModel maps for members.
// Properties with the same name (Id, Name, Email, Phone, Photo) are copied automatically;
// ForMember is only needed when the name or the type differs.
public class MemberProfile : Profile
{
    public MemberProfile()
    {
        CreateMap<Member, MemberViewModel>()
            .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()));

        // Membership fields (PlanName, status, dates) are filled by MemberService
        CreateMap<Member, MemberDetailsViewModel>()
            .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()))
            .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth.ToShortDateString()))
            .ForMember(d => d.Address, o => o.MapFrom(s =>
                $"{s.Address.BuildingNumber} - {s.Address.Street} - {s.Address.City}"))
            .ForMember(d => d.PlanName, o => o.Ignore())
            .ForMember(d => d.MembershipStatus, o => o.Ignore())
            .ForMember(d => d.MembershipStartDate, o => o.Ignore())
            .ForMember(d => d.MembershipEndDate, o => o.Ignore());
    }
}
