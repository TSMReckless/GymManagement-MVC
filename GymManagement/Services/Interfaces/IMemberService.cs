using GymManagement.ViewModels.MemberViewModels;

namespace GymManagement.Services.Interfaces;

public interface IMemberService
{
    IEnumerable<MemberViewModel> GetAllMembers();

    // null → the member doesn't exist
    MemberDetailsViewModel? GetMemberDetails(int id);
}
