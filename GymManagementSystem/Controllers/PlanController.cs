using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.IRepositories;
using GymManagementSystem.IServices;
using GymManagementSystem.Repositories;
using GymManagementSystem.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planSrevice;
        // private readonly GymDbContext dbContext= new GymDbContext();
        //  private readonly IPlanRepository _planRepository = new PlanRepository ();
     
       
        public PlanController(IPlanService planService)
        {
       this._planSrevice= planService;

        }
        public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
        {
            // var plans =await dbContext.Plans.AsNoTracking().ToListAsync();
            var planViewModel = await _planSrevice.GetAllAsync(cancellationToken);
            
            return View(planViewModel);
        }
        public async Task<IActionResult> Edit(int id, CancellationToken cancellation)
        {
          var UpdatePlanViewModel= await _planSrevice.GetToUpdateAsync(id , cancellation);
            if (UpdatePlanViewModel is null)
            {
                TempData["ErrorMessage"] = "Plan Cant Be Updated";
                return RedirectToAction(nameof(Index));
            }
            return View(UpdatePlanViewModel);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit(int id,UpdatePlanViewModel updatedPlan,CancellationToken cancellation)
        {
            if(!ModelState.IsValid) {
                Console.WriteLine("Error Count :" + ModelState.ErrorCount);
                return View(updatedPlan);
            }
           var result =await  _planSrevice.UpdateAsync(id, updatedPlan, cancellation);
        
            if (result )
            {
                TempData["SuccessMessage"] = "plan updated successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError("","Db Update Error");
                return View(updatedPlan);
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id,CancellationToken cancellation)
        {
            var result = await _planSrevice.ToggleActivationAsync(id, cancellation);
            if (result)
            {
                TempData["SuccessMessage"] = "plan status updated successfully";
              //  return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Plan Status Cant Be Updated";
              //  return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
