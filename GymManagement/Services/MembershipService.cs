using AutoMapper;
using GymManagement.Models;
using GymManagement.Repositories.Interfaces;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.MembershipViewModels;

namespace GymManagement.Services;

public class MembershipService : IMembershipService
{
    private readonly IMembershipRepository _membershipRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly IPlanRepository _planRepository;
    private readonly IMapper _mapper;

    public MembershipService(IMembershipRepository membershipRepository, IMemberRepository memberRepository,
        IPlanRepository planRepository, IMapper mapper)
    {
        _membershipRepository = membershipRepository;
        _memberRepository = memberRepository;
        _planRepository = planRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
    {
        // ct: ct → named argument: skips the predicate (stays null = all memberships)
        // To show only active + upcoming, pass a filter instead:
        //   var now = DateTime.Now;
        //   GetAllMembershipsWithMemberAndPlanAsync(m => m.EndDate > now, ct)
        var memberships = await _membershipRepository.GetAllMembershipsWithMemberAndPlanAsync(ct: ct);

        // Rules are in MappingProfiles/MembershipProfile.cs
        return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
    }

    // The dropdowns only help the user; every rule is checked again here,
    // because a request can carry any member or plan id.
    public async Task<string?> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
    {
        // Rule 1: the member exists
        if (model.MemberId is not int memberId || !await _memberRepository.AnyAsync(m => m.Id == memberId, ct))
            return "Choose a member from the list";

        // Rule 2: the plan exists and can still be sold
        if (model.PlanId is not int planId)
            return "Choose a plan from the list";
        var plan = await _planRepository.GetByIdAsync(planId, ct);
        if (plan is null || !plan.IsActive)
            return "This plan is not available anymore";

        // Rule 3: empty = today; a date before today is refused.
        // .Date drops the time, so "today" itself is never refused because of the hour.
        var now = DateTime.Now;
        var startDate = model.StartDate?.Date ?? now.Date;
        if (startDate < now.Date)
            return "Start date can't be in the past";

        // Rule 4: queue, don't overlap. If the member still has a membership,
        // the new one starts when the latest one ends.
        var latestEndDate = await _membershipRepository.GetLatestEndDateAsync(memberId, now, ct);
        if (latestEndDate.HasValue && startDate < latestEndDate.Value)
            startDate = latestEndDate.Value;

        // Rule 5: EndDate is calculated here, from the start date AFTER the queue,
        // so a renewal still gets the full plan duration.
        // CreatedAt is left empty: the database sets it (GETDATE()).
        var membership = new Membership
        {
            MemberId = memberId,
            PlanId = plan.Id,
            StartDate = startDate,
            EndDate = startDate.AddDays(plan.DurationDays)
        };

        _membershipRepository.Add(membership);
        return await _membershipRepository.SaveChangesAsync(ct) > 0
            ? null
            : "The membership couldn't be saved. Try again.";
    }

    // By membership id, not member id: with the queue a member can have two (active + upcoming).
    // A queued membership after the cancelled one keeps its dates (a gap is left, as in the lecture).
    public async Task<bool?> CancelMembershipAsync(int membershipId, CancellationToken ct = default)
    {
        // tracking: true → EF sees the EndDate change below and SaveChanges writes it
        var membership = await _membershipRepository.FirstOrDefaultAsync(
            m => m.Id == membershipId, tracking: true, ct: ct);
        if (membership is null)
            return null;

        var now = DateTime.Now;
        if (membership.EndDate <= now)
            return false;   // already ended: nothing to cancel

        if (membership.StartDate > now)
        {
            // Upcoming: it never happened, so no history to keep
            _membershipRepository.Delete(membership);
        }
        else
        {
            // Active: end it now; the row stays as history (Status becomes "Expired" by itself)
            membership.EndDate = now;
            membership.UpdatedAt = now;
        }

        return await _membershipRepository.SaveChangesAsync(ct) > 0;
    }

    // Every member, including the ones with a membership: they can renew (rule 4 queues it)
    public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
    {
        var members = await _memberRepository.GetAllAsync(ct);
        return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
    }

    // Active plans only: an inactive plan would be refused by rule 2 anyway
    public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
    {
        var plans = await _planRepository.GetActivePlansAsync(ct);
        return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
    }
}
