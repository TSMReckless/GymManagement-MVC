using GymManagement.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers;

public class PlanController : Controller
{
    private readonly IPlanRepository _planRepository;

    // No "new" anywhere: the DI container builds PlanRepository
    // (and the GymDbContext it needs) and passes it in here
    public PlanController(IPlanRepository planRepository)
    {
        _planRepository = planRepository;
    }

    // GET /Plan  → all plans, active and inactive
    public IActionResult Index()
    {
        var plans = _planRepository.GetAll();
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

        var plan = _planRepository.GetById(id);
        if (plan is null)
        {
            return NotFound();
        }

        // ViewData: controller → view, this request only (the title in _Layout)
        ViewData["Title"] = "Edit plan";
        return View(plan);
    }
}
