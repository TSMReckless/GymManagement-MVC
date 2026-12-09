using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers;

public class MemberController : Controller
{
    private const string NotFoundMessage = "Member not found";

    private readonly IMemberService _memberService;

    public MemberController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    public IActionResult Index() => View(_memberService.GetAllMembers());

    public IActionResult Details(int id)
    {
        var member = _memberService.GetMemberDetails(id);
        return member is null ? BackToIndexWithError(NotFoundMessage) : View(member);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CreateMemberViewModel model)
    {
        AddUniquenessErrors(model.Email, model.Phone);
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (!_memberService.CreateMember(model))
        {
            ModelState.AddModelError(nameof(model.PhotoFile), "The file is not a valid JPG or PNG image");
            return View(model);
        }

        TempData["SuccessMessage"] = "Member added successfully";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        var model = _memberService.GetMemberToUpdate(id);
        return model is null ? BackToIndexWithError(NotFoundMessage) : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit([FromRoute] int id, UpdateMemberViewModel model)
    {
        AddUniquenessErrors(model.Email, model.Phone, excludeId: id);
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = _memberService.UpdateMember(id, model);
        if (result is null)
        {
            return BackToIndexWithError(NotFoundMessage);
        }

        TempData["SuccessMessage"] = "Member updated successfully";
        return RedirectToAction(nameof(Details), new { id });
    }

    // Confirmation page only, deletes nothing
    public IActionResult Delete(int id)
    {
        var member = _memberService.GetMemberDetails(id);
        return member is null ? BackToIndexWithError(NotFoundMessage) : View(member);
    }

    // Delete happens on POST only, never on a GET link
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var result = _memberService.DeleteMember(id);

        if (result is null)
        {
            return BackToIndexWithError(NotFoundMessage);
        }

        if (result == false)
        {
            return BackToIndexWithError("Can't delete a member with an active membership. Cancel it first.");
        }

        TempData["SuccessMessage"] = "Member deleted successfully";
        return RedirectToAction(nameof(Index));
    }

    // Serves the member's photo; 404 lets the view fall back to the default avatar
    public IActionResult Picture(int id)
    {
        var path = _memberService.GetPhotoPath(id);
        if (path is null)
        {
            return NotFound();
        }

        var contentType = Path.GetExtension(path) == ".png" ? "image/png" : "image/jpeg";
        return PhysicalFile(path, contentType);
    }

    private void AddUniquenessErrors(string? email, string? phone, int excludeId = 0)
    {
        if (!string.IsNullOrWhiteSpace(email) && _memberService.IsEmailTaken(email, excludeId))
        {
            ModelState.AddModelError("Email", "This email is already registered");
        }

        if (!string.IsNullOrWhiteSpace(phone) && _memberService.IsPhoneTaken(phone, excludeId))
        {
            ModelState.AddModelError("Phone", "This phone number is already registered");
        }
    }

    private IActionResult BackToIndexWithError(string message)
    {
        TempData["ErrorMessage"] = message;
        return RedirectToAction(nameof(Index));
    }
}
