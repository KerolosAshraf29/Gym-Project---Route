using Gym_Project.Reposotries.Interfaces;
using Gym_Project.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Project.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;

        public MemberController(IMemberService memberService)
        {
            this.memberService = memberService;
        }

        #region Get All Members
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await memberService.GetAllMemberAsync(ct);

            return View(result);
        }
        #endregion


        #region Get Member Details
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            {
                var result = await memberService.GetMemberDetailsAsync(id, ct);
                if (result is null)
                {
                    TempData["ErrorMessage"] = "Member Not Found";
                    return RedirectToAction(nameof(Index));
                }
                return View(result);

            }
        #endregion
        }
    }
}