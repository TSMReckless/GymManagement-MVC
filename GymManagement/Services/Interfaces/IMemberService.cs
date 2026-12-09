using GymManagement.ViewModels.MemberViewModels;

namespace GymManagement.Services.Interfaces;

public interface IMemberService
{
    IEnumerable<MemberViewModel> GetAllMembers();
    MemberDetailsViewModel? GetMemberDetails(int id);

    bool IsEmailTaken(string email, int excludeId = 0);
    bool IsPhoneTaken(string phone, int excludeId = 0);

    bool CreateMember(CreateMemberViewModel model);

    UpdateMemberViewModel? GetMemberToUpdate(int id);
    bool? UpdateMember(int id, UpdateMemberViewModel model);

    // null = not found, false = has an active membership, true = deleted
    bool? DeleteMember(int id);

    string? GetPhotoPath(int id);
}
