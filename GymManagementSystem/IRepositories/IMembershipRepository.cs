using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.IRepositories
{
    public interface IMembershipRepository
    {
        public  Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken cancellation);
    }
}
