using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.PlanViewModels
{
    public class UpdatePlanViewModel
    {
        [Display(Name ="Plan")]
        public string PlanName { get; set; } = default!;

        [Required(ErrorMessage = "description is required")]
        [Length(10, 500, ErrorMessage = "description must be between 10 and 500")]
        public string Description { get; set; } = default!;
        [Display(Name ="Duration [In Days]")]
        [Required(ErrorMessage = "DurationDays is required")]
        [Range(1, 365, ErrorMessage = "DurationDays mustbe between 1 and 365")]
        public int DurationDays { get; set; }
        [Display(Name ="Price [EGP]")]
        [Required(ErrorMessage = "Price is required")]
        [Range(0.1, 1000, ErrorMessage = "Price must be between 0.1 and 1000")]
        public Decimal Price { get; set; }
    }
}
