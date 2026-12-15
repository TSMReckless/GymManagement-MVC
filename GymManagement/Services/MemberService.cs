using AutoMapper;
using GymManagement.Models;
using GymManagement.Repositories.Interfaces;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.MemberViewModels;

namespace GymManagement.Services;

public class MemberService : IMemberService
{
    private const string PhotoFolder = "members";

    private readonly IMemberRepository _memberRepository;
    private readonly IAttachmentService _attachments;
    private readonly IMapper _mapper;

    public MemberService(IMemberRepository memberRepository, IAttachmentService attachments, IMapper mapper)
    {
        _memberRepository = memberRepository;
        _attachments = attachments;
        _mapper = mapper;
    }

    public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
    {
        var members = await _memberRepository.GetAllAsync(ct);
        return _mapper.Map<IEnumerable<MemberViewModel>>(members);
    }

    public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
    {
        var member = await _memberRepository.GetByIdWithMembershipsAsync(id, ct);
        if (member is null)
        {
            return null;
        }

        var details = _mapper.Map<MemberDetailsViewModel>(member);
        AddCurrentMembership(details, member);
        return details;
    }

    public Task<bool> IsEmailTakenAsync(string email, int excludeId = 0, CancellationToken ct = default)
        => _memberRepository.IsEmailTakenAsync(email, excludeId, ct);

    public Task<bool> IsPhoneTakenAsync(string phone, int excludeId = 0, CancellationToken ct = default)
        => _memberRepository.IsPhoneTakenAsync(phone, excludeId, ct);

    public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
    {
        var member = _mapper.Map<Member>(model);

        if (model.PhotoFile is not null)
        {
            var fileName = _attachments.Upload(model.PhotoFile, PhotoFolder);
            if (fileName is null)
            {
                return false;
            }
            member.Photo = fileName;
        }

        _memberRepository.Add(member);
        return await _memberRepository.SaveChangesAsync(ct) > 0;
    }

    public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
    {
        var member = await _memberRepository.GetByIdAsync(id, ct);
        return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
    }

    public async Task<bool?> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
    {
        // Load the real row and map onto it, so Id, photo and birth date stay
        var member = await _memberRepository.GetByIdAsync(id, ct);
        if (member is null)
        {
            return null;
        }

        _mapper.Map(model, member);
        member.UpdatedAt = DateTime.Now;

        // member is tracked (GetByIdAsync uses FindAsync), so no Update() call:
        // SaveChanges writes only the columns that actually changed
        return await _memberRepository.SaveChangesAsync(ct) > 0;
    }

    public async Task<bool?> DeleteMemberAsync(int id, CancellationToken ct = default)
    {
        var member = await _memberRepository.GetByIdAsync(id, ct);
        if (member is null)
        {
            return null;
        }

        if (await _memberRepository.HasActiveMembershipAsync(id, ct))
        {
            return false;
        }

        var photo = member.Photo;
        _memberRepository.Delete(member);
        var deleted = await _memberRepository.SaveChangesAsync(ct) > 0;

        if (deleted && photo is not null)
        {
            _attachments.Delete(photo, PhotoFolder);
        }

        return deleted;
    }

    public async Task<string?> GetPhotoPathAsync(int id, CancellationToken ct = default)
    {
        var photo = (await _memberRepository.GetByIdAsync(id, ct))?.Photo;
        return photo is null ? null : _attachments.GetPath(photo, PhotoFolder);
    }

    // The running membership, or the next upcoming one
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
