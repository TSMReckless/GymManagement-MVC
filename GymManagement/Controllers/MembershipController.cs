using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.MembershipViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagement.Controllers;

// Memberships pages: Index (list), Create, then Cancel
[Authorize]
public class MembershipController : Controller
{
    private readonly IMembershipService _membershipService;

    public MembershipController(IMembershipService membershipService)
    {
        _membershipService = membershipService;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
        => View(await _membershipService.GetAllMembershipsAsync(ct));

    // memberId comes from the "New membership" button on Member/Details,
    // so that member is already chosen (asp-for selects the option with the same id)
    public async Task<IActionResult> Create(int? memberId, CancellationToken ct)
    {
        await PopulateDropdownsAsync(ct);
        // StartDate is already today (default in CreateMembershipViewModel)
        return View(new CreateMembershipViewModel { MemberId = memberId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            // null = saved; otherwise the reason it was refused
            var error = await _membershipService.CreateMembershipAsync(model, ct);
            if (error is null)
            {
                TempData["SuccessMessage"] = "Membership created successfully";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", error);
        }

        // Both failures end here: the dropdowns don't come back with the form,
        // so they are filled again before showing it
        await PopulateDropdownsAsync(ct);
        return View(model);
    }

    // POST + anti-forgery: cancelling changes data, so a link (GET) or a forged request can't trigger it
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, CancellationToken ct)
    {
        var result = await _membershipService.CancelMembershipAsync(id, ct);

        if (result is null)
            TempData["ErrorMessage"] = "Membership not found";
        else if (result == false)
            TempData["ErrorMessage"] = "This membership has already ended";
        else
            TempData["SuccessMessage"] = "Membership cancelled successfully";

        return RedirectToAction(nameof(Index));
    }

    // private: a public method in a controller would become a page with its own URL.
    // One await after the other: both use the same DbContext, which can't run two queries at once.
    private async Task PopulateDropdownsAsync(CancellationToken ct)
    {
        var members = await _membershipService.GetMembersForDropDownAsync(ct);
        var plans = await _membershipService.GetPlansForDropDownAsync(ct);

        // SelectListItem(text shown, value sent) â€” typed, so no "Id" / "Name" strings to mistype
        ViewBag.Members = members.Select(m => new SelectListItem(m.Name, m.Id.ToString())).ToList();
        ViewBag.Plans = plans
            .Select(p => new SelectListItem($"{p.Name} ({p.DurationDays} days)", p.Id.ToString()))
            .ToList();
    }
}

