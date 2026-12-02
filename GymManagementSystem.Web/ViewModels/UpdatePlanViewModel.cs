using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Web.ViewModels
{
    public class UpdatePlanViewModel
    {
        [Display(Name = "Plan")]
        public string PlanName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please enter a description for the plan.")]
        [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters.")]
        public string Description { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please enter the duration of the plan in days.")]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days.")]
        [Display(Name = "Duration (days)")]
        public int DurationDays { get; set; }
        [Required(ErrorMessage = "Please enter the price of the plan.")]
        [Range(0.01, 10000.00, ErrorMessage = "Price must be between $0.01 and EGP 10,000.00.")]
        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }
    }
};