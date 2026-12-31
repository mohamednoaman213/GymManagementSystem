using GymManagementSystem.IRepositories;
using GymManagementSystem.IServices;
using GymManagementSystem.Repositories;
using GymManagementSystem.ViewModels.PlanViewModels;
using System.Threading;

namespace GymManagementSystem.Services
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;
        public PlanService(IPlanRepository planRepository, IMembershipRepository membershipRepository) 
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllAsync(CancellationToken cancellation) 
        {
            var plans = await _planRepository.GetAllAsync(cancellation);
            var planViewModel = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive

            });
            return planViewModel;

        }
        public async Task<UpdatePlanViewModel?> GetToUpdateAsync (int id , CancellationToken cancellation)
        {
            var plan = await _planRepository.GetByIdAsync(id, cancellation);
            if (plan is null || !plan.IsActive)
           return null;

            
            if (await HasCurrentActiveMembership(id,cancellation))
                return null;

            var UpdatePlanViewModel = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationDays = plan.DurationDays

            };
            return UpdatePlanViewModel;
        }

        public async Task<bool> UpdateAsync(int id, UpdatePlanViewModel updatedPlan, CancellationToken cancellation)
        {
            var plan = await _planRepository.GetByIdAsync(id, cancellation);
            if (plan is null || !plan.IsActive)
                return false;

            if (await HasCurrentActiveMembership(id, cancellation))
                return false;
            plan.Price = updatedPlan.Price;
            plan.Description = updatedPlan.Description;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.Now;
            var result = await _planRepository.UpdatedAsync(cancellation) > 0;
            return result;
            //if(result >0)
            //    return true;
            //else
            //    return false;
        }
        public async Task<bool> ToggleActivationAsync(int id ,CancellationToken cancellation)
        {
            var plan = await _planRepository.GetByIdAsync(id, cancellation);
            if (plan is null || (plan.IsActive && await HasCurrentActiveMembership(id,cancellation)))
                return false;
            plan.IsActive = !plan.IsActive;
            //var result = await _planRepository.UpdatedAsync(cancellation)>0;
            return await _planRepository.UpdatedAsync(cancellation) > 0;
        }

        #region Helper Methods
        private async Task<bool> HasCurrentActiveMembership(int id,CancellationToken cancellation)
        {
         return   await _membershipRepository.AnyAsync(x => x.PlanId == id && x.EndDate > DateTime.Now, cancellation);
        }
        #endregion

    }
}
