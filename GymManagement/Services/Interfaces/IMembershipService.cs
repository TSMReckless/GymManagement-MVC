using GymManagement.ViewModels.MembershipViewModels;

namespace GymManagement.Services.Interfaces;

public interface IMembershipService
{
    Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);

    // null = saved; otherwise the reason it was refused, ready to show on the form
    Task<string?> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default);

    // null = not found, false = already ended (nothing to cancel), true = cancelled.
    // Upcoming → deleted; active → ends now and stays as history.
    Task<bool?> CancelMembershipAsync(int membershipId, CancellationToken ct = default);

    // Dropdowns of the New membership form
    Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default);
    Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default);
}
