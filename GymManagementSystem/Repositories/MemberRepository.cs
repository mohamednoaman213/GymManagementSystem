using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken cancellation = default)
        => await _dbContext.Members.AsNoTracking().ToListAsync(cancellation);



        public async Task<Member?> GetByIdWithCurrentOrUpcomingMembership(int id,DateTime now, CancellationToken cancellation = default)
        {
            var memberWithPlanDetails = await _dbContext.Members
                 .Include(x => x.MemberSubscriptions.Where(ms => ms.MemberId == id && ms.EndDate> now)
                 .OrderBy(x=>x.StartDate).Take(1))
                 .ThenInclude(x=>x.Plan)
                 .FirstOrDefaultAsync(x=>x.Id == id);
            return memberWithPlanDetails;

        }
    }
}
