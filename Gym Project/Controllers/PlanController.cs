using Gym_Project.Contexts;
using Gym_Project.Entities;
using Gym_Project.Reposotries.Classes;
using Gym_Project.Reposotries.Interfaces;
using Gym_Project.ViewModel.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym_Project.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository PlanRepo;
        private readonly IMembershipRepository MembershipRepo;

        public PlanController(IPlanRepository PlanRepo , IMembershipRepository MembershipRepo)
        {
            this.PlanRepo = PlanRepo;
            this.MembershipRepo = MembershipRepo;
        }
        public async Task<IActionResult> Index()
        {
            var Plans = await PlanRepo.GetAllAsync();

            var PlanVM = Plans.Select(P => new PlanViewModel()
            {
                Id = P.ID,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                Price = P.Price,
                IsActive = P.IsActivity
            });
            return View(PlanVM);
        }

        #region Edit Actions
        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default)
        {
            var plan = await PlanRepo.GetByIdAsync(id , ct);
            if (plan is null || !plan.IsActivity)
            {
                // Error message 
                return RedirectToAction(nameof(Index));
            }
            var HasMemberships = await MembershipRepo
                .AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now , ct);
            if (HasMemberships)
            {
                // Error message 
                return RedirectToAction(nameof(Index));
            }

            EditPlanViewModel PlanVM = new EditPlanViewModel()
            {
                Name = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
            };
            return View(PlanVM);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id , EditPlanViewModel plan , CancellationToken ct)
        {
            var planDb = await PlanRepo.GetByIdAsync(id);

            if (planDb is null || !planDb.IsActivity)
            {
                // Error message 
                return RedirectToAction(nameof(Index));
            }

            var HasMemberships = await MembershipRepo
               .AnyAsync(M => M.PlanId == id  && M.EndDate > DateTime.Now, ct);
            if (HasMemberships)
            {
                // Error message 
                return RedirectToAction(nameof(Index));
            }

            planDb.Price = plan.Price;
            planDb.Description = plan.Description;
            planDb.DurationDays = plan.DurationDays;
            planDb.UodatedAt = DateTime.Now;

            var result = await PlanRepo.UpdateAsync(ct);
            if (result > 0)
            {
                // success Message
                return RedirectToAction(nameof(Index));
            }

            // Model Error 
            ModelState.AddModelError(string.Empty , "Failed to Update Plan, try again Late...");
            return View(plan);
        }
        #endregion
    }
}
