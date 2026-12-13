using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Web.ViewModels
{
    public class CreateSessionViewModel
    {
        [Required]
        public string Description { get; set; } = null!;
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a trainer.")]
        public int TrainerId { get; set; }
        [Required]
        [Range(1, 25)]
        public int Capacity { get; set; }
        [Required]
        public DateTime? StartDate { get; set; }
        [Required]
        public DateTime? EndDate { get; set; }
    }
}