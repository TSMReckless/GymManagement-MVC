using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers;

public class PlanController : Controller
{
    private readonly IPlanService _planService;

    public PlanController(IPlanService planService)
    {
        _planService = planService;
    }

    public IActionResult Index()
    {
        var plans = _planService.GetAllPlans();
        return View(plans);
    }

    public IActionResult Edit(int id)
    {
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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit([FromRoute] int id, UpdatePlanViewModel model)
    {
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
            ModelState.AddModelError(string.Empty,
                "This plan can't be edited: it is inactive or has active memberships.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Plan updated successfully";
        return RedirectToAction(nameof(Index));
    }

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
