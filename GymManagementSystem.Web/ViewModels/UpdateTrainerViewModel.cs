using System.ComponentModel.DataAnnotations;
using GymManagementSystem.Data.Enums;

namespace GymManagementSystem.Web.ViewModels;

public class UpdateTrainerViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;


    [Required(ErrorMessage = "Email is required.")]
    [StringLength(100)]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string Email { get; set; } = string.Empty;


    [Required(ErrorMessage = "Phone number is required.")]
    [RegularExpression(@"^01[0125][0-9]{8}$",
        ErrorMessage = "Enter a valid Egyptian mobile number.")]
    public string Phone { get; set; } = string.Empty;


    [Required(ErrorMessage = "Specialty is required.")]
    [EnumDataType(typeof(Specialties))]
    public Specialties? Specialties { get; set; }


    [Required(ErrorMessage = "Building number is required.")]
    [Range(1, 9000)]
    [Display(Name = "Building Number")]
    public int BuildingNumber { get; set; }


    [Required(ErrorMessage = "Street is required.")]
    [StringLength(100)]
    public string Street { get; set; } = string.Empty;


    [Required(ErrorMessage = "City is required.")]
    [StringLength(100)]
    public string City { get; set; } = string.Empty;
}