using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Web.ViewModels;

public class UpdateSessionViewModel
{
    public int Id { get; set; }
    [Required]
    public string Description { get; set; } = null!;
    [Required]
    [Range(1, int.MaxValue)]
    [Display(Name = "Trainer")]
    public int TrainerId { get; set; }
    [Required]
    [Display(Name = "Start Date")]
    public DateTime? StartDate { get; set; }
    [Required]
    [Display(Name = "End Date")]
    public DateTime? EndDate { get; set; }
}