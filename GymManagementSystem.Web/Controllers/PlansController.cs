using Microsoft.AspNetCore.Mvc;
using GymManagementSystem.Web.ViewModels;
using GymManagementSystem.Web.Services.Interfaces;

namespace GymManagementSystem.Web.Controllers;

public class PlansController : Controller
{
    private readonly IPlanService _planService;

    public PlansController(IPlanService planService)
    {
        _planService = planService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct = default)
    {
        var plans = await _planService.GetAllPlansAsync(ct);
        return View(plans);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
    {
        var plan = await _planService.GetPlanToEditAsync(id, ct);
        if (plan == null)
        {
            TempData["ErrorMessage"] = "Plan cannot be edited. It may not exist or has active memberships.";
            return RedirectToAction(nameof(Index));
        }
        return View(plan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel updatedPlan, CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
        {
            return View(updatedPlan);
        }

        var updateResult = await _planService.UpdatePlanAsync(id, updatedPlan, ct);

        if (!updateResult)
        {
            ModelState.AddModelError(string.Empty, "Failed to update the plan. Please try again.");
            return View(updatedPlan);
        }

        TempData["SuccessMessage"] = "Plan updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
    {
        var toggleResult = await _planService.TogglePlanStatusAsync(id, ct);

        if (!toggleResult)
        {
            TempData["ErrorMessage"] = "Failed to toggle the plan status. Please try again.";
        }
        else
        {
            TempData["SuccessMessage"] = "Plan status toggled successfully.";
        }

        return RedirectToAction(nameof(Index));
    }
}