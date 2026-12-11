using Microsoft.AspNetCore.Mvc;
using GymManagementSystem.Web.ViewModels;
using GymManagementSystem.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Web.Controllers;

public class MembershipsController : Controller
{
    private readonly IMembershipService _membershipService;

    public MembershipsController(IMembershipService membershipService)
    {
        _membershipService = membershipService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct = default)
    {
        var memberships = await _membershipService.GetAllMembershipsAsync(ct);
        return View(memberships);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? memberId, CancellationToken ct = default)
    {
        ViewBag.Members = new SelectList(await _membershipService.GetMembersForDropDownAsync(ct), "Id", "Name");
        ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropDownAsync(ct), "Id", "Name");
        return View(new CreateMembershipViewModel { MemberId = memberId ?? 0, StartDate = DateTime.Now });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateMembershipViewModel newMembership, CancellationToken ct = default)
    {
        if (ModelState.IsValid)
        {
            var result = await _membershipService.CreateMembershipAsync(newMembership, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership created successfully.";
                return RedirectToAction(nameof(Index));
            }
        }
        ModelState.AddModelError(string.Empty, "Failed to create membership.");
        ViewBag.Members = new SelectList(await _membershipService.GetMembersForDropDownAsync(ct), "Id", "Name");
        ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropDownAsync(ct), "Id", "Name");
        return View(newMembership);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int membershipId, CancellationToken ct = default)
    {
        var result = await _membershipService.CancelMembershipAsync(membershipId, ct);
        if (result)
        {
            TempData["SuccessMessage"] = "Membership canceled successfully.";
            return RedirectToAction(nameof(Index));
        }
        ModelState.AddModelError(string.Empty, "Failed to cancel membership.");
        return RedirectToAction(nameof(Index));
    }
}