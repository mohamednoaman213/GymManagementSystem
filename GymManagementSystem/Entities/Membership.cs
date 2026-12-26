namespace GymManagementSystem.Entities
{
    public class Membership:BaseEntity
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Plan Plan { get; set; }
        public Member Member { get; set; }
        public int PlanId { get; set; }
        public int MemberId { get; set; }
        public string Status => StartDate <= DateTime.UtcNow ? "Active" : "Upcoming";
    }
}
