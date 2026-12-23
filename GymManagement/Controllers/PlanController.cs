using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace GymManagement.Controllers;

[Authorize]
public class PlanController : Controller
{
    private readonly IPlanService _planService;

    public PlanController(IPlanService planService)
    {
        _planService = planService;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var plans = await _planService.GetAllPlansAsync(ct);
        return View(plans);
    }

    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        if (id <= 0)
        {
            return NotFound();
        }

        var model = await _planService.GetPlanToUpdateAsync(id, ct);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _planService.UpdatePlanAsync(id, model, ct);

        if (result is null)
        {
            return NotFound();
        }

        if (result == false)
        {
            ModelState.AddModelError(string.Empty,
                "This plan can't be edited: it is inactive or has active memberships.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Plan updated successfully";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
    {
        var result = await _planService.ToggleStatusAsync(id, ct);

        if (result is null)
        {
            return NotFound();
        }

        if (result == true)
        {
            TempData["SuccessMessage"] = "Plan status updated";
        }
        else
        {
            TempData["ErrorMessage"] = "Can't deactivate a plan that has active memberships";
        }

        return RedirectToAction(nameof(Index));
    }
}

