using Microsoft.AspNetCore.Mvc;
using GymManagementSystem.Web.ViewModels;
using GymManagementSystem.Web.Services.Interfaces;

namespace GymManagementSystem.Web.Controllers;

public class TrainersController : Controller
{
    private readonly ITrainerService _trainerService;

    public TrainersController(ITrainerService trainerService)
    {
        _trainerService = trainerService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct = default)
    {
        var members = await _trainerService.GetAllTrainersAsync(ct);
        return View(members);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken ct = default)
    {
        var trainerDetails = await _trainerService.GetTrainerDetailsAsync(id, ct);
        if (trainerDetails == null)
        {
            TempData["ErrorMessage"] = "Trainer not found.";
            return RedirectToAction(nameof(Index));
        }
        return View(trainerDetails);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTrainerViewModel newTrainer, CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
        {
            return View(newTrainer);
        }

        var result = await _trainerService.CreateTrainerAsync(newTrainer, ct);
        if (!result)
        {
            ModelState.AddModelError(string.Empty, "Failed to create trainer. Please check the details and try again.");
            return View(newTrainer);
        }
        TempData["SuccessMessage"] = "Trainer created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
    {
        var trainer = await _trainerService.GetTrainerToUpdateAsync(id, ct);
        if (trainer == null)
        {
            TempData["ErrorMessage"] = "Trainer not found.";
            return RedirectToAction(nameof(Index));
        }
        return View(trainer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, UpdateTrainerViewModel updatedTrainer, CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
        {
            return View(updatedTrainer);
        }

        var updateResult = await _trainerService.UpdateTrainerAsync(id, updatedTrainer, ct);
        if (!updateResult)
        {
            ModelState.AddModelError(string.Empty, "Failed to update trainer. Please check the details and try again.");
            return View(updatedTrainer);
        }
        TempData["SuccessMessage"] = "Trainer updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
    {
        var trainer = await _trainerService.GetTrainerToDeleteAsync(id, ct);
        if (trainer == null)
        {
            TempData["ErrorMessage"] = "Trainer not found.";
            return RedirectToAction(nameof(Index));
        }
        return View(trainer);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
    {
        var deleteResult = await _trainerService.DeleteTrainerAsync(id, ct);
        if (!deleteResult)
        {
            TempData["ErrorMessage"] = "Failed to delete trainer. The trainer may have active sessions or does not exist.";
            return RedirectToAction(nameof(Index));
        }
        TempData["SuccessMessage"] = "Trainer deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
