using GymManagment.Services.Interfaces;
using GymManagment.ViewModels.Sessions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagment.Controllers
{
    [Authorize]
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? search, CancellationToken ct)
        {
            var sessions = await _sessionService.GetAllSessionsAsync(search, ct);
            return View(sessions);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found";
                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await PopulateDropDownAsync(ct);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropDownAsync(ct);
                return View(model);
            }

            var isCreated = await _sessionService.CreateSessionAsync(model, ct);
            if (!isCreated)
            {
                ModelState.AddModelError(string.Empty, "Invalid session data. Please check dates, capacity, and trainer.");
                await PopulateDropDownAsync(ct);
                return View(model);
            }

            TempData["SuccessMessage"] = "Session scheduled successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var model = await _sessionService.GetSessionForUpdateAsync(id, ct);
            if (model is null)
                return NotFound();

            await PopulateDropDownAsync(ct);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel model, CancellationToken ct)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                await PopulateDropDownAsync(ct);
                return View(model);
            }

            var isUpdated = await _sessionService.UpdateSessionAsync(model, ct);
            if (!isUpdated)
            {
                ModelState.AddModelError(string.Empty, "Unable to update session. Ensure the session hasn't started and dates/trainer are valid.");
                await PopulateDropDownAsync(ct);
                return View(model);
            }

            TempData["SuccessMessage"] = "Session updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var model = await _sessionService.GetSessionForDeleteAsync(id, ct);
            if (model is null)
                return NotFound();

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var isDeleted = await _sessionService.DeleteSessionAsync(id, ct);
            if (!isDeleted)
            {
                TempData["ErrorMessage"] = "Unable to delete session. It may have already started or does not exist.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Session deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropDownAsync(CancellationToken ct)
        {
            ViewBag.Trainers = new SelectList(
                await _sessionService.GetTrainersDropdownAsync(ct),
                "Id",
                "Name");
        }
    }
}