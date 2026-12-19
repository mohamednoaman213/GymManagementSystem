using GymManagementSystem.Entities;

namespace GymManagementSystem.IRepositories
{
    public interface IPlanRepository
    {
        public  Task<IEnumerable<Plan>> GetAllAsync(CancellationToken cancellationToken = default);
        public Task<Plan?> GetByIdAsync(int id ,CancellationToken cancellationToken = default);
        public Task<int> UpdatedAsync(CancellationToken cancellation);
    }
}
