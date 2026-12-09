using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers;

// The controller only handles HTTP: read the request, call the service, pick the response.
// Business rules and mapping live in PlanService.
public class PlanController : Controller
{
    private readonly IPlanService _planService;

    public PlanController(IPlanService planService)
    {
        _planService = planService;
    }

    // GET /Plan  → all plans, active and inactive
    public IActionResult Index()
    {
        var plans = _planService.GetAllPlans();
        return View(plans);
    }

    // GET /Plan/Edit/5  → form filled with the plan's current values
    public IActionResult Edit(int id)
    {
        // Invalid id → stop early, no database call
        if (id <= 0)
        {
            return NotFound();
        }

        var model = _planService.GetPlanToUpdate(id);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    // POST /Plan/Edit/5  → save, then redirect (Post/Redirect/Get)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit([FromRoute] int id, UpdatePlanViewModel model)
    {
        // Server-side validation: the [Required] / [Range] rules on the ViewModel
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = _planService.UpdatePlan(id, model);

        if (result is null)
        {
            return NotFound();
        }

        if (result == false)
        {
            // "" = not tied to one field → shown by asp-validation-summary="ModelOnly"
            ModelState.AddModelError(string.Empty,
                "This plan can't be edited: it is inactive or has active memberships.");
            return View(model);
        }

        // TempData survives the redirect (one read), ViewData wouldn't
        TempData["SuccessMessage"] = "Plan updated successfully";
        return RedirectToAction(nameof(Index));
    }

    // POST /Plan/ToggleStatus/5  → activate / deactivate.
    // POST (not a link) because it changes data.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ToggleStatus(int id)
    {
        var result = _planService.ToggleStatus(id);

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
