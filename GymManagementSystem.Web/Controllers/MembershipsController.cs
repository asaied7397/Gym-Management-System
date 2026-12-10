using Microsoft.AspNetCore.Mvc;
using GymManagementSystem.Web.ViewModels;
using GymManagementSystem.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Web.Controllers;

public class MembershipsController : Controller
{
    private readonly IMembershipService _memberService;

    public MembershipsController(IMembershipService memberService)
    {
        _memberService = memberService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct = default)
    {
        var memberships = await _memberService.GetAllMembershipsAsync(ct);
        return View(memberships);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? memberId, CancellationToken ct = default)
    {
        ViewBag.Members = new SelectList(await _memberService.GetMembersForDropDownAsync(ct), "Id", "Name");
        ViewBag.Plans = new SelectList(await _memberService.GetPlansForDropDownAsync(ct), "Id", "Name");
        return View(new CreateMembershipViewModel { MemberId = memberId ?? 0, StartDate = DateTime.Now });
    }
}
