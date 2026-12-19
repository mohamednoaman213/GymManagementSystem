using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Entities
{
    public class Plan:BaseEntity
    {
        public string Name { get; set; } = default!;
        [Required(ErrorMessage ="description is required")]
        [Length(10 ,500,ErrorMessage ="description must be between 10 and 500")]
        public string Description { get; set; }= default!;
        [Required(ErrorMessage = "DurationDays is required")]
        [Range(1,365,ErrorMessage ="DurationDays mustbe between 1 and 365")]
        public int DurationDays { get; set; }
        [Required(ErrorMessage = "Price is required")]
        [Range(0.1,1000,ErrorMessage = "Price must be between 0.1 and 1000")]
        public Decimal Price { get; set; }
        public bool IsActive { get; set; }



        #region Relations
        public ICollection<Membership> PlanSubscriptions { get; set; } = new HashSet<Membership>();
        #endregion
    }
}
