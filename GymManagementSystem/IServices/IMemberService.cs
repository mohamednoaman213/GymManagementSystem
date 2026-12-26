using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.IServices
{
    public interface IMemberService
    {
        public Task<IEnumerable<MemberViewModel>> GetAllAsync(CancellationToken cancellation = default);
        public Task<MemberDetailsViewModel?> GetMemberDetailsWithPlanAsync(int id,CancellationToken cancellation = default);
    }
}
