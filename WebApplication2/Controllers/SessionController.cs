using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplication2.Services.Classes;
using WebApplication2.Services.Interfaces;
using WebApplication2.View_Model.Sessions;

namespace WebApplication2.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var sessions = await _sessionService.GetAllSessionAsync(ct);
            return View(sessions);
        }
        public async Task<IActionResult> Create(int trainerid, CancellationToken ct)
        {
            await PopulateTrainersAsync(ct);
            // next full hour, so the default is in the future and has no seconds
            var now = DateTime.Now;
            var start = now.Date.AddHours(now.Hour + 1);
            return View(new CreateSessionViewModel() { TrainerId = trainerid, StartDate = start, EndDate = start.AddHours(1) });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var error = await _sessionService.CreateSessionAsync(model, ct);
                if (error is null)
                {
                    TempData["SuccessMessage"] = "Session Scheduled Successfully";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", error);
            }
            await PopulateTrainersAsync(ct);
            return View(model);
        }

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

        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var model = await _sessionService.GetSessionToUpdateAsync(id, ct);
            if (model is null)
            {
                TempData["ErrorMessage"] = "Only upcoming sessions can be edited";
                return RedirectToAction(nameof(Index));
            }
            await PopulateTrainersAsync(ct);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateSessionViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var error = await _sessionService.UpdateSessionAsync(id,model,ct);
                if (error is null)
                {
                    TempData["SuccessMessage"] = "Session Updated Successfully";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", error);
            }
            await PopulateTrainersAsync(ct);
            return View(model);
        }

        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null || session.Status != "Upcoming")
            {
                TempData["ErrorMessage"] = "Only upcoming sessions can be deleted";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            if (await _sessionService.DeleteSessionAsync(id, ct))
                TempData["SuccessMessage"] = "Session Deleted Successfully";
            else
                TempData["ErrorMessage"] = "Can't Delete This Session";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateTrainersAsync(CancellationToken ct)
        {
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForDropDownAsync(ct), "Id", "Name");
        }
    }
}
