using GymManagementSystem.Entities;

namespace GymManagementSystem.IRepositories
{
    public interface IMemberRepository
    {
        public Task<IEnumerable<Member>> GetAllAsync(CancellationToken cancellation = default);
        public Task<Member?> GetByIdWithCurrentOrUpcomingMembership(int id,DateTime now,CancellationToken cancellation = default);
    }
}
