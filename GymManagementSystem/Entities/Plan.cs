using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Entities
{
    public class Plan:BaseEntity
    {
        public string Name { get; set; } = default!;
      
        public string Description { get; set; }= default!;
      
        public int DurationDays { get; set; }
       
        public Decimal Price { get; set; }
        public bool IsActive { get; set; }



        #region Relations
        public ICollection<Membership> PlanSubscriptions { get; set; } = new HashSet<Membership>();
        #endregion
    }
}
