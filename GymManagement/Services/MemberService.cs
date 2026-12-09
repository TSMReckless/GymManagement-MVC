using AutoMapper;
using GymManagement.Models;
using GymManagement.Repositories.Interfaces;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.MemberViewModels;

namespace GymManagement.Services;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;
    private readonly IMapper _mapper;

    public MemberService(IMemberRepository memberRepository, IMapper mapper)
    {
        _memberRepository = memberRepository;
        _mapper = mapper;
    }

    public IEnumerable<MemberViewModel> GetAllMembers()
    {
        var members = _memberRepository.GetAll();

        // Rules are in MappingProfiles/MemberProfile.cs
        return _mapper.Map<IEnumerable<MemberViewModel>>(members);
    }

    public MemberDetailsViewModel? GetMemberDetails(int id)
    {
        var member = _memberRepository.GetById(id);
        if (member is null)
        {
            return null;
        }

        var details = _mapper.Map<MemberDetailsViewModel>(member);

        AddCurrentMembership(details, member);
        return details;
    }

    // The membership that hasn't ended yet (the running one, or the next one)
    private static void AddCurrentMembership(MemberDetailsViewModel details, Member member)
    {
        var current = member.Memberships
            .Where(ms => ms.EndDate > DateTime.Now)
            .OrderBy(ms => ms.StartDate)
            .FirstOrDefault();

        if (current is null)
        {
            return;
        }

        details.PlanName = current.Plan.Name;
        details.MembershipStatus = current.StartDate <= DateTime.Now ? "Active" : "Upcoming";
        details.MembershipStartDate = current.StartDate.ToShortDateString();
        details.MembershipEndDate = current.EndDate.ToShortDateString();
    }
}
