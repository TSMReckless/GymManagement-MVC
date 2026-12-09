using AutoMapper;
using GymManagement.Models;
using GymManagement.ViewModels.MemberViewModels;

namespace GymManagement.MappingProfiles;

// Properties with the same name are copied automatically;
// ForMember is only needed when the name or the type differs.
public class MemberProfile : Profile
{
    public MemberProfile()
    {
        // ----- Entity → ViewModel (pages that show data) -----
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

        // Edit form, filled from the entity (Address is flattened)
        CreateMap<Member, UpdateMemberViewModel>()
            .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNumber))
            .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
            .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));

        // ----- ViewModel → Entity (forms that save data) -----
        CreateMap<CreateMemberViewModel, Member>()
            .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth!.Value))
            .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender!.Value))
            .ForMember(d => d.Address, o => o.MapFrom(s => new Address
            {
                BuildingNumber = s.BuildingNumber,
                Street = s.Street,
                City = s.City
            }))
            .ForMember(d => d.Photo, o => o.Ignore());   // set by MemberService after upload

        // Copied ONTO the existing entity: Name is never changed,
        // the address fields are written into the existing Address object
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
