using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.IRepositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories
{
    public class MembershipRepository :IMembershipRepository
    {
        private readonly GymDbContext _dbContext;
        public MembershipRepository(GymDbContext dbContext)
        {
            this ._dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<Membership,bool>> predicate,CancellationToken cancellation)
        {
            var Memberships =_dbContext.Memberships.ToList();
            Memberships.Any();
            return await _dbContext.Memberships.AnyAsync(predicate,cancellation);
        }
    }
}
