using GymManagementSystem.Contexts;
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
        public PlanController(IPlanRepository _planRepository)
        {
            this._planRepository = _planRepository;
        }
        public async Task<IActionResult> Index(CancellationToken cancellationToken=default)
        {
            // var plans =await dbContext.Plans.AsNoTracking().ToListAsync();
            var plans =await _planRepository.GetAllAsync(cancellationToken);
            return View(plans);
        }
        public IActionResult IndexTest()
        {
            return View();
        }
    }
}
