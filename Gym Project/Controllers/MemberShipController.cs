using Gym_Project.Services.Interfaces;
using Gym_Project.ViewModel.Memberships;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gym_Project.Controllers
{
    public class MemberShipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MemberShipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        public async Task<IActionResult> Index()
        {
            var memberships = await _membershipService.GetCurrentMembershipsAsync();
            return View(memberships);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateDropdownsAsync();
            return View(new CreateMemberShipViewModel
            {
                StartDate = DateTime.Today
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberShipViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(model.MemberId, model.PlanId);
                return View(model);
            }

            var result = await _membershipService.CreateMembershipAsync(model);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                await PopulateDropdownsAsync(model.MemberId, model.PlanId);
                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _membershipService.CancelMembershipAsync(id);
            if (result.Success)
                TempData["SuccessMessage"] = result.Message;
            else
                TempData["ErrorMessage"] = result.Message;

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdownsAsync(int? selectedMemberId = null, int? selectedPlanId = null)
        {
            var members = await _membershipService.GetAvailableMembersForDropdownAsync();
            var plans = await _membershipService.GetActivePlansForDropdownAsync();

            ViewBag.Members = new SelectList(members, "Id", "Name", selectedMemberId);
            ViewBag.Plans = new SelectList(plans, "Id", "Name", selectedPlanId);
        }
    }
}