using GymManagementSystem.ViewModels.PlanViewModels;

namespace GymManagementSystem.IServices
{
    public interface IPlanService
    {
        public Task<IEnumerable<PlanViewModel>> GetAllAsync(CancellationToken cancellation);
        public Task<UpdatePlanViewModel?> GetToUpdateAsync(int id, CancellationToken cancellation);
        public Task<bool> UpdateAsync(int id, UpdatePlanViewModel updatedPlan, CancellationToken cancellation);
        public Task<bool> ToggleActivationAsync(int id, CancellationToken cancellation);
    }
}
