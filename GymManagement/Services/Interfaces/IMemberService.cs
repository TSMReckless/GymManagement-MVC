using GymManagement.ViewModels.MemberViewModels;

namespace GymManagement.Services.Interfaces;

public interface IMemberService
{
    IEnumerable<MemberViewModel> GetAllMembers();

    // null → the member doesn't exist
    MemberDetailsViewModel? GetMemberDetails(int id);

    bool IsEmailTaken(string email, int excludeId = 0);
    bool IsPhoneTaken(string phone, int excludeId = 0);

    // false → the photo isn't a real JPG/PNG
    bool CreateMember(CreateMemberViewModel model);

    UpdateMemberViewModel? GetMemberToUpdate(int id);

    // null → not found / true → saved
    bool? UpdateMember(int id, UpdateMemberViewModel model);

    // null → not found / false → has an active membership / true → deleted
    bool? DeleteMember(int id);

    // Full path of the member's photo, or null
    string? GetPhotoPath(int id);
}
