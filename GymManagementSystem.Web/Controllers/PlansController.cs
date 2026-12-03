using Microsoft.AspNetCore.Mvc;
using GymManagementSystem.Web.Repositories.Interfaces;
using GymManagementSystem.Data.Entities;
using GymManagementSystem.Web.ViewModels;

namespace GymManagementSystem.Web.Controllers;

public class PlansController : Controller
{
    private readonly IPlanRepository _planRepo;
    private readonly IMembershipRepository _membershipRepo;

    public PlansController(IPlanRepository planRepo, IMembershipRepository membershipRepo)
    {
        _planRepo = planRepo;
        _membershipRepo = membershipRepo;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct = default)
    {
        var plans = await _planRepo.GetAllPlansAsync(ct);
        var planViewModels = new List<PlanCardViewModel>();

        foreach (var plan in plans)
        {
            var isLocked = await _membershipRepo.AnyActiveMembershipAsync(
                m => m.PlanId == plan.Id &&
                     m.EndDate >= DateTime.Today,
                ct
            );

            planViewModels.Add(new PlanCardViewModel
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
                IsActive = plan.IsActive,
                IsLocked = isLocked
            });

        }
        return View(planViewModels);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
    {
        var plan = await _planRepo.GetPlanByIdAsync(id, ct);

        if (plan == null || !plan.IsActive)
        {
            return RedirectToAction(nameof(Index));
        }

        var hasActiveMembership = await _membershipRepo.AnyActiveMembershipAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

        if (hasActiveMembership)
        {
            TempData["ErrorMessage"] = "Cannot edit this plan because there are active memberships associated with it.";
            return RedirectToAction(nameof(Index));
        }

        var updatePlanViewModel = new UpdatePlanViewModel
        {
            PlanName = plan.Name,
            Description = plan.Description,
            DurationDays = plan.DurationDays,
            Price = plan.Price
        };

        TempData["SuccessMessage"] = "Plan is ready to be edited.";
        return View(updatePlanViewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel updatedPlan, CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
        {
            return View(updatedPlan);
        }

        var existingPlan = await _planRepo.GetPlanByIdAsync(id, ct);

        if (existingPlan == null || !existingPlan.IsActive)
        {
            return RedirectToAction(nameof(Index));
        }

        var hasActiveMembership = await _membershipRepo.AnyActiveMembershipAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

        if (hasActiveMembership)
        {
            TempData["ErrorMessage"] = "Cannot edit this plan because there are active memberships associated with it.";
            return RedirectToAction(nameof(Index));
        }

        existingPlan.Description = updatedPlan.Description;
        existingPlan.DurationDays = updatedPlan.DurationDays;
        existingPlan.Price = updatedPlan.Price;

        var result = await _planRepo.UpdatePlanAsync(ct);
        if (result <= 0)
        {
            ModelState.AddModelError(string.Empty, "An error occurred while updating the plan. Please try again.");
            return View(updatedPlan);
        }

        TempData["SuccessMessage"] = "Plan updated successfully.";
        return RedirectToAction(nameof(Index));
    }
}