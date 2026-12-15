using AutoMapper;
using GymManagement.Models;
using GymManagement.ViewModels.MembershipViewModels;

namespace GymManagement.MappingProfiles;

public class MembershipProfile : Profile
{
    public MembershipProfile()
    {
        // Id, MemberId, StartDate, EndDate, Status → same name, copied automatically.
        // MemberName / PlanName would also fill by flattening (Member + Name, Plan + Name);
        // written out so a rename breaks loudly instead of leaving the column empty.
        CreateMap<Membership, MembershipViewModel>()
            .ForMember(d => d.MemberName, o => o.MapFrom(s => s.Member.Name))
            .ForMember(d => d.PlanName, o => o.MapFrom(s => s.Plan.Name));

        // Dropdowns of the New membership form: Id and Name (and DurationDays) copy by name.
        // Without these two lines the page compiles but fails when it opens.
        CreateMap<Member, MemberSelectListViewModel>();
        CreateMap<Plan, PlanSelectListViewModel>();
    }
}
