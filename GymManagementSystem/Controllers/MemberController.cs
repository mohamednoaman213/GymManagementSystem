using GymManagementSystem.IServices;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllAsync(ct);
            return View(members);
        }
        public async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct)
        {
            var memberDetailsVM = await _memberService.GetMemberDetailsWithPlanAsync(id, ct);
            if (memberDetailsVM is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
               return RedirectToAction(nameof(Index));

            }
            else
            {
                return View(memberDetailsVM);
            }
        }
    }
}