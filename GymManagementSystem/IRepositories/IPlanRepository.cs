using GymManagementSystem.Entities;

namespace GymManagementSystem.IRepositories
{
    public interface IPlanRepository
    {
        public  Task<IEnumerable<Plan>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}
