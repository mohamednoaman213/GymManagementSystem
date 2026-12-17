using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories
{
    public class PlanRepository :IPlanRepository

    {

       // private readonly GymDbContext dbContext = new GymDbContext();
        private readonly GymDbContext _dbContext;
        public PlanRepository(GymDbContext _dbContext)
        {
            this._dbContext = _dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken cancellationToken=default)
        {
            var Plans= await _dbContext.Plans.AsNoTracking().ToListAsync();
            return Plans;
        }
    }
}
