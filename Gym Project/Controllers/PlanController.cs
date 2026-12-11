using Gym_Project.Services.Classes;
using Gym_Project.Services.Interfaces;
using Gym_Project.ViewModel.Plan;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Project.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService planService;

        public PlanController(IPlanService planService)
        {
            this.planService = planService;
        }

        #region Get All Plans
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var PlansVm = await planService.GetAllPlanAsync(ct);

            return View(PlansVm);
        }
        #endregion

        #region Edit Plans
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var PlanVM = await planService.GetPlanToUpdateAsync(id, ct);
            if (PlanVM is null)
            {
                TempData["ErrorMessage"] = "This Plan Cannot Be Updated !!";
                return RedirectToAction(nameof(Index));
            }

            return View(PlanVM);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct)
        {
            var result = await planService.UpdatePlanAsync(id, plan, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "This Plan Updated Successfully !";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed to Update Plan, try again Late...");
                return View(plan);
            }
        }
        #endregion
        #region Active & DeactivePlan
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
            var Result = await planService.ToggleActivationAsync(id, ct);
            if (Result)
                TempData["SuccessMessage"] = "Plan Status Changed Successfully!!";
            else
                TempData["ErrorMessage"] = "Failed to Change Status!!";
            return RedirectToAction(nameof(Index));

        }
        #endregion
    }
}