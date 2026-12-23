using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace GymManagement.Controllers;

// CancellationToken ct in an action is filled by ASP.NET Core: it fires when the browser
// closes the request, so the database query stops too.
[Authorize]
public class MemberController : Controller
{
    private const string NotFoundMessage = "Member not found";

    private readonly IMemberService _memberService;

    public MemberController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
        => View(await _memberService.GetAllMembersAsync(ct));

    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var member = await _memberService.GetMemberDetailsAsync(id, ct);
        return member is null ? BackToIndexWithError(NotFoundMessage) : View(member);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
    {
        await AddUniquenessErrorsAsync(model.Email, model.Phone, 0, ct);
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (!await _memberService.CreateMemberAsync(model, ct))
        {
            ModelState.AddModelError(nameof(model.PhotoFile), "The file is not a valid JPG or PNG image");
            return View(model);
        }

        TempData["SuccessMessage"] = "Member added successfully";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var model = await _memberService.GetMemberToUpdateAsync(id, ct);
        return model is null ? BackToIndexWithError(NotFoundMessage) : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, UpdateMemberViewModel model, CancellationToken ct)
    {
        await AddUniquenessErrorsAsync(model.Email, model.Phone, id, ct);
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _memberService.UpdateMemberAsync(id, model, ct);
        if (result is null)
        {
            return BackToIndexWithError(NotFoundMessage);
        }

        TempData["SuccessMessage"] = "Member updated successfully";
        return RedirectToAction(nameof(Details), new { id });
    }

    // Confirmation page only, deletes nothing
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var member = await _memberService.GetMemberDetailsAsync(id, ct);
        return member is null ? BackToIndexWithError(NotFoundMessage) : View(member);
    }

    // Delete happens on POST only, never on a GET link
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        var result = await _memberService.DeleteMemberAsync(id, ct);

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
    public async Task<IActionResult> Picture(int id, CancellationToken ct)
    {
        var path = await _memberService.GetPhotoPathAsync(id, ct);
        if (path is null)
        {
            return NotFound();
        }

        var contentType = Path.GetExtension(path) == ".png" ? "image/png" : "image/jpeg";
        return PhysicalFile(path, contentType);
    }

    private async Task AddUniquenessErrorsAsync(string? email, string? phone, int excludeId, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(email) && await _memberService.IsEmailTakenAsync(email, excludeId, ct))
        {
            ModelState.AddModelError("Email", "This email is already registered");
        }

        if (!string.IsNullOrWhiteSpace(phone) && await _memberService.IsPhoneTakenAsync(phone, excludeId, ct))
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

