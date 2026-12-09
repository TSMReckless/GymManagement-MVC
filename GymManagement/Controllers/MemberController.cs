using GymManagement.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers;

public class MemberController : Controller
{
    private readonly IMemberService _memberService;

    public MemberController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    // GET /Member
    public IActionResult Index()
    {
        var members = _memberService.GetAllMembers();
        return View(members);
    }

    // GET /Member/Details/5
    public IActionResult Details(int id)
    {
        var member = _memberService.GetMemberDetails(id);
        if (member is null)
        {
            // As in the slides: back to the list with a red toast, not a 404 page
            TempData["ErrorMessage"] = "Member not found";
            return RedirectToAction(nameof(Index));
        }

        return View(member);
    }
}
