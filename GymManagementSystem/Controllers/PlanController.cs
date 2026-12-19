using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.IRepositories;
using GymManagementSystem.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        // private readonly GymDbContext dbContext= new GymDbContext();
        //  private readonly IPlanRepository _planRepository = new PlanRepository ();
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;
        public PlanController(IPlanRepository planRepository,IMembershipRepository membershipRepository)
        {
            this._planRepository = planRepository;
            this._membershipRepository = membershipRepository;
        }
        public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
        {
            // var plans =await dbContext.Plans.AsNoTracking().ToListAsync();
            var plans = await _planRepository.GetAllAsync(cancellationToken);
            return View(plans);
        }
        public async Task<IActionResult> Edit(int id, CancellationToken cancellation)
        {
            var plan = await _planRepository.GetByIdAsync(id, cancellation);
            if (plan is null || !plan.IsActive) {
                TempData["ErrorMessage"] = "plan cannot be updated because either not active or not found";
                return RedirectToAction(nameof(Index));
            
            }
            var hasActiveMembership= await _membershipRepository.AnyAsync(x=>x.PlanId==id && x.EndDate>DateTime.Now,cancellation);
            if (hasActiveMembership) {
                TempData["ErrorMessage"] = "plan cannot be updated because it has active membership";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id,Plan updatedPlan,CancellationToken cancellation)
        {
            if(!ModelState.IsValid) {
                Console.WriteLine("Error Count :" + ModelState.ErrorCount);
                return View(updatedPlan);
            }
            var plan = await _planRepository.GetByIdAsync(id, cancellation);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "plan cannot be updated because either not active or not found";
                return RedirectToAction(nameof(Index));

            }
            var hasActiveMembership = await _membershipRepository.AnyAsync(x => x.PlanId == id && x.EndDate > DateTime.Now, cancellation);
            if (hasActiveMembership)
            {
                TempData["ErrorMessage"] = "plan cannot be updated because it has active membership";
                return RedirectToAction(nameof(Index));
            }
          plan.Price = updatedPlan.Price;
            plan.Description = updatedPlan.Description;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.UpdatedAt= DateTime.Now;
           var result= await _planRepository.UpdatedAsync(cancellation);
            if (result >0)
            {
                TempData["SuccessMessage"] = "plan updated successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                return View(updatedPlan);
            }
        }
    }
}
