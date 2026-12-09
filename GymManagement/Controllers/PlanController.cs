using GymManagement.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers;

public class PlanController : Controller
{
    // GET /Plan  → all plans, active and inactive
    public IActionResult Index()
    {
        // Session 02: the controller creates the DbContext itself.
        // Session 03 replaces this with a repository + dependency injection.
        using var context = new GymDbContext();

        var plans = context.Plans
            .AsNoTracking()          // read-only page, no change tracking needed
            .OrderBy(p => p.Price)
            .ToList();

        return View(plans);
    }
}
