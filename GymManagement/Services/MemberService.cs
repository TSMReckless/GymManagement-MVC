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

    public IEnumerable<MemberViewModel> GetAllMembers()
    {
        // Rules are in MappingProfiles/MemberProfile.cs
        return _mapper.Map<IEnumerable<MemberViewModel>>(_memberRepository.GetAll());
    }

    public MemberDetailsViewModel? GetMemberDetails(int id)
    {
        var member = _memberRepository.GetByIdWithMemberships(id);
        if (member is null)
        {
            return null;
        }

        var details = _mapper.Map<MemberDetailsViewModel>(member);
        AddCurrentMembership(details, member);
        return details;
    }

    public bool IsEmailTaken(string email, int excludeId = 0) => _memberRepository.IsEmailTaken(email, excludeId);

    public bool IsPhoneTaken(string phone, int excludeId = 0) => _memberRepository.IsPhoneTaken(phone, excludeId);

    public bool CreateMember(CreateMemberViewModel model)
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

        // CreatedAt (JoinDate) is left empty → the database sets GETDATE()
        _memberRepository.Add(member);
        return _memberRepository.SaveChanges() > 0;
    }

    public UpdateMemberViewModel? GetMemberToUpdate(int id)
    {
        var member = _memberRepository.GetById(id);
        return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
    }

    public bool? UpdateMember(int id, UpdateMemberViewModel model)
    {
        // Load the real row first, then copy the form ONTO it.
        // _mapper.Map<Member>(model) would create a new object (Id = 0, no photo, no birth date).
        var member = _memberRepository.GetById(id);
        if (member is null)
        {
            return null;
        }

        _mapper.Map(model, member);
        member.UpdatedAt = DateTime.Now;

        _memberRepository.Update(member);
        return _memberRepository.SaveChanges() > 0;
    }

    public bool? DeleteMember(int id)
    {
        var member = _memberRepository.GetById(id);
        if (member is null)
        {
            return null;
        }

        if (_memberRepository.HasActiveMembership(id))
        {
            return false;
        }

        var photo = member.Photo;
        _memberRepository.Delete(member);
        var deleted = _memberRepository.SaveChanges() > 0;

        // Remove the file only after the row is really gone
        if (deleted && photo is not null)
        {
            _attachments.Delete(photo, PhotoFolder);
        }

        return deleted;
    }

    public string? GetPhotoPath(int id)
    {
        var photo = _memberRepository.GetById(id)?.Photo;
        return photo is null ? null : _attachments.GetPath(photo, PhotoFolder);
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
