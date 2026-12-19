using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories
{
    public class PlanRepository : IPlanRepository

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

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            //var plan =await _dbContext.Plans.FindAsync([id],cancellationToken); 
            return await _dbContext.Plans.FindAsync([id], cancellationToken);
            
        }
        public async Task<int> UpdatedAsync(CancellationToken cancellation)
        {
          
            try {
                return await _dbContext.SaveChangesAsync(cancellation); 
            
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
                
        }
    }
}
