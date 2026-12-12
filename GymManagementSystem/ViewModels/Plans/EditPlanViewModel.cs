using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Plans
{
    public class EditPlanViewModel
    {
        public int Id { get; set; }
        [Display(Name = "Name")]
        public string PlanName { get; set; }
        [Required(ErrorMessage = "Description is required")]
        [StringLength(200, MinimumLength =5, ErrorMessage = "Description cannot exceed 200 characters")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Duration is required")]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365")]
        [Display(Name = "Duration (days)")]
        public int DurationDays { get; set; }
        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, 10000, ErrorMessage = "Price must be a positive number")]
        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }

    }
}
