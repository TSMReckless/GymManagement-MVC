using System.Diagnostics;
using GymManagement.Models;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers;

public class HomeController : Controller
{
    private readonly IMemberService _members;
    private readonly ITrainerService _trainers;
    private readonly IPlanService _plans;
    private readonly IMembershipService _memberships;

    public HomeController(IMemberService members, ITrainerService trainers,
        IPlanService plans, IMembershipService memberships)
    {
        _members = members;
        _trainers = trainers;
        _plans = plans;
        _memberships = memberships;
    }

    // Dashboard: totals across the whole gym plus the memberships that still run
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var members = await _members.GetAllMembersAsync(ct);
        var trainers = await _trainers.GetAllTrainersAsync(ct);
        var plans = await _plans.GetAllPlansAsync(ct);
        var memberships = (await _memberships.GetAllMembershipsAsync(ct)).ToList();

        // Status is read from the dates: running now, starts later, or already over
        var now = DateTime.Now;
        var model = new DashboardViewModel
        {
            MemberCount = members.Count(),
            TrainerCount = trainers.Count(),
            PlanCount = plans.Count(),
            ActivePlanCount = plans.Count(p => p.IsActive),
            ActiveMembershipCount = memberships.Count(m => m.StartDate <= now && m.EndDate > now),
            UpcomingMembershipCount = memberships.Count(m => m.StartDate > now),
            ExpiringSoonCount = memberships.Count(m => m.StartDate <= now && m.EndDate > now && m.EndDate <= now.AddDays(7)),
            CurrentMemberships = memberships
                .Where(m => m.EndDate > now)   // running or upcoming
                .OrderBy(m => m.EndDate)
                .Take(6)
                .ToList()
        };

        return View(model);
    }

    public IActionResult Privacy() => View();

    // The error page must show even when the user isn't logged in
    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
