using GymManagementSystem.Web.Services.Interfaces;
using GymManagementSystem.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Web.Controllers
{
    public class SessionsController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionsController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var sessions = await _sessionService.GetAllSessionsAsync(ct);
            return View(sessions);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            var trainers = await _sessionService.GetTrainersForDropDownAsync(ct);
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name");
            return View(new CreateSessionViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel newSession, CancellationToken ct = default)
        {
            if (ModelState.IsValid)
            {
                var result = await _sessionService.CreateSessionAsync(newSession, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Session scheduled successfully.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Failed to schedule session. Please check the dates and trainer availability.");
            }

            var trainers = await _sessionService.GetTrainersForDropDownAsync(ct);
            ViewBag.Trainers = new SelectList(
                trainers,
                "Id",
                "Name",
                newSession.TrainerId
            );
            return View(newSession);
        }


        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);

            if (session is null)
            {
                return NotFound();
            }

            return View(session);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var session = await _sessionService.GetSessionToUpdateAsync(id, ct);

            if (session is null)
            {
                TempData["ErrorMessage"] = "Session does not exist or can no longer be edited.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForDropDownAsync(ct),
                "Id",
                "Name",
                session.TrainerId);
            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateSessionViewModel updatedSession, CancellationToken ct = default)
        {
            updatedSession.Id = id;
            if (ModelState.IsValid)
            {
                var result = await _sessionService.UpdateSessionAsync(id, updatedSession, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Session updated successfully.";
                    return RedirectToAction(nameof(Details), new { id });
                }

                ModelState.AddModelError(string.Empty, "Failed to update session. Check session status, dates and trainer availability.");
            }

            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForDropDownAsync(ct),
                "Id",
                "Name",
                updatedSession.TrainerId);
            return View(updatedSession);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var session = await _sessionService.GetSessionToDeleteAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session does not exist or can no longer be deleted.";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken ct = default)
        {
            var result = await _sessionService.DeleteSessionAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Session deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete session. Only upcoming sessions can be deleted.";
            }
            return RedirectToAction(nameof(Index));
        }

    }
}