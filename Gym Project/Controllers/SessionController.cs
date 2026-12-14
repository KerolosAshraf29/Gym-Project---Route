using Gym_Project.Services.Interfaces;
using Gym_Project.ViewModel.Session;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gym_Project.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        public async Task<IActionResult> Index()
        {
            var sessions = await _sessionService.GetAllSessionsAsync();
            return View(sessions);
        }

        public async Task<IActionResult> Details(int id)
        {
            var session = await _sessionService.GetSessionByIdAsync(id);
            if (session is null)
                return NotFound();

            return View(session);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateTrainersDropdownAsync();
            return View(new CreateSessionViewModel
            {
                StartDate = DateTime.Now.AddHours(1),
                EndDate = DateTime.Now.AddHours(2),
                Capacity = 10
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateTrainersDropdownAsync(model.TrainerId);
                return View(model);
            }

            var result = await _sessionService.CreateSessionAsync(model);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                await PopulateTrainersDropdownAsync(model.TrainerId);
                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _sessionService.GetSessionForUpdateAsync(id);
            if (model is null)
            {
                TempData["ErrorMessage"] = "Only upcoming sessions can be edited.";
                return RedirectToAction(nameof(Index));
            }

            await PopulateTrainersDropdownAsync(model.TrainerId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateTrainersDropdownAsync(model.TrainerId);
                return View(model);
            }

            var result = await _sessionService.UpdateSessionAsync(id, model);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                await PopulateTrainersDropdownAsync(model.TrainerId);
                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var session = await _sessionService.GetSessionByIdAsync(id);
            if (session is null)
                return NotFound();

            if (session.Status != "Upcoming")
            {
                TempData["ErrorMessage"] = "Only upcoming sessions can be deleted.";
                return RedirectToAction(nameof(Details), new { id });
            }

            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _sessionService.DeleteSessionAsync(id);
            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Message;
                return RedirectToAction(nameof(Details), new { id });
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateTrainersDropdownAsync(int? selectedTrainerId = null)
        {
            var trainers = await _sessionService.GetTrainersForDropdownAsync();
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name", selectedTrainerId);
        }
    }
}