using GymManagementSystem.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly GymDbContext dbContext= new GymDbContext();

        public async Task<IActionResult> Index()
        {
            var plans =await dbContext.Plans.ToListAsync();
            return View(plans);
        }
        public IActionResult IndexTest()
        {
            return View();
        }
    }
}
