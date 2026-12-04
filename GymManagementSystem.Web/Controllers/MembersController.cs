using Microsoft.AspNetCore.Mvc;
using GymManagementSystem.Web.ViewModels;
using GymManagementSystem.Web.Services.Interfaces;

namespace GymManagementSystem.Web.Controllers;

public class MembersController : Controller
{
    private readonly IMemberService _memberService;

    public MembersController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct = default)
    {
        var members = await _memberService.GetAllMembersAsync(ct);
        return View(members);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken ct = default)
    {
        var memberDetails = await _memberService.GetMemberWithMembershipsAsync(id, ct);
        if (memberDetails == null)
        {
            TempData["ErrorMessage"] = "Member not found.";
            return RedirectToAction(nameof(Index));
        }
        return View(memberDetails);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateMemberViewModel newMember, CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
        {
            return View(newMember);
        }

        var result = await _memberService.CreateMemberAsync(newMember, ct);
        if (!result)
        {
            ModelState.AddModelError(string.Empty, "Failed to create member. Please check the details and try again.");
            return View(newMember);
        }
        TempData["SuccessMessage"] = "Member created successfully.";
        return RedirectToAction(nameof(Index));
    }
}
