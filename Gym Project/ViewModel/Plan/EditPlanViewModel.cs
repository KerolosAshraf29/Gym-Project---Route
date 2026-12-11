using System.ComponentModel.DataAnnotations;

namespace Gym_Project.ViewModel.Plan
{
    public class EditPlanViewModel
    {
        public string Name { get; set; }
        [Required(ErrorMessage ="Description is required")]
        public string Description { get; set; }
        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }
        [Range (1,365, ErrorMessage ="Duration Must Between 1-365 days")]
        public int DurationDays { get; set; }
    }
}
