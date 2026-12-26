using GymManagementSystem.IRepositories;
using GymManagementSystem.IServices;
using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllAsync(CancellationToken cancellation = default)
        {
            var members= await _memberRepository.GetAllAsync(cancellation);
            var membersViewModels = members.Select(x => new MemberViewModel()
            {
                Id = x.Id,
                Name = x.Name,
                Phone = x.Phone,
                Photo = x.Photo,
                Email = x.Email,
                Gender = x.Gender.ToString()

            });
            return membersViewModels;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsWithPlanAsync(int id, CancellationToken cancellation = default)
        {
            var now = DateTime.UtcNow;
            var member= await _memberRepository.GetByIdWithCurrentOrUpcomingMembership(id, now,cancellation);
            if (member == null) 
                return null;
            var memberDetailsViewModel = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Phone = member.Phone,
                Photo = member.Photo,
                Email = member.Email,
                DateOfBirth=member.DateOfBirth.ToShortDateString(),
                Address=$"{member.Address.BuildingNumber} - {member.Address.Street} _ {member.Address.City}",
                PlanName= member.MemberSubscriptions.FirstOrDefault()?.Plan.Name,
                MembershipStartDate= member.MemberSubscriptions.FirstOrDefault()?.StartDate.ToShortDateString(),
                MembershipEndDate = member.MemberSubscriptions.FirstOrDefault()?.EndDate.ToShortDateString(),

                //MemberShipStatus=member.MemberSubscriptions.FirstOrDefault() is null ? null :
                //member.MemberSubscriptions.FirstOrDefault()?.StartDate <= now ?"Active":"Upcoming"
                MemberShipStatus = member.MemberSubscriptions.FirstOrDefault() is null ? null :
                member.MemberSubscriptions.FirstOrDefault()?.Status
            };
          return memberDetailsViewModel;
        }
    }
}
