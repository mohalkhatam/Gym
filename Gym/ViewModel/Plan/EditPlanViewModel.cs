using System.ComponentModel.DataAnnotations;

namespace Gym.ViewModel.Plan
{
    public class EditPlanViewModel
    {
        public string Name { get; set; }
        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }
        [Display(Name = "Price (EGP")]
        [Required(ErrorMessage = "Price is required")]
        public decimal Price { get; set; }
        [Range(1,365, ErrorMessage = "Duration Must be between 1 and 365 day")]
        public int DurationDays { get; set; }

    }
}
