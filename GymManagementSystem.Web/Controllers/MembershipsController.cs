using Microsoft.AspNetCore.Mvc;
using GymManagementSystem.Web.ViewModels;
using GymManagementSystem.Web.Services.Interfaces;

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
}
