using GymManagement.ViewModels.MemberViewModels;

namespace GymManagement.Services.Interfaces;

public interface IMemberService
{
    Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
    Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);

    Task<bool> IsEmailTakenAsync(string email, int excludeId = 0, CancellationToken ct = default);
    Task<bool> IsPhoneTakenAsync(string phone, int excludeId = 0, CancellationToken ct = default);

    Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);

    Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default);
    Task<bool?> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default);

    // null = not found, false = has an active membership, true = deleted
    Task<bool?> DeleteMemberAsync(int id, CancellationToken ct = default);

    Task<string?> GetPhotoPathAsync(int id, CancellationToken ct = default);
}
