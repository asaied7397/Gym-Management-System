using System.ComponentModel.DataAnnotations;
using GymManagementSystem.Data.Enums;

namespace GymManagementSystem.Web.ViewModels;

public class CreateTrainerViewModel
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(50, MinimumLength = 3,
        ErrorMessage = "Name must be between 3 and 50 characters.")]
    [Display(Name = "Full Name")]
    public string Name { get; set; } = string.Empty;


    [Required(ErrorMessage = "Email is required.")]
    [StringLength(100,
        ErrorMessage = "Email cannot exceed 100 characters.")]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    [DataType(DataType.EmailAddress)]
    public string Email { get; set; } = string.Empty;


    [Required(ErrorMessage = "Phone number is required.")]
    [RegularExpression(@"^01[0125][0-9]{8}$",
        ErrorMessage = "Enter a valid Egyptian mobile number.")]
    [DataType(DataType.PhoneNumber)]
    public string Phone { get; set; } = string.Empty;


    [Required(ErrorMessage = "Date of birth is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "Date of Birth")]
    public DateOnly? DateOfBirth { get; set; }


    [Required(ErrorMessage = "Gender is required.")]
    [EnumDataType(typeof(Gender))]
    public Gender? Gender { get; set; }


    [Required(ErrorMessage = "Specialty is required.")]
    [EnumDataType(typeof(Specialties))]
    public Specialties? Specialties { get; set; }


    [Required(ErrorMessage = "Building number is required.")]
    [Range(1, 9000,
        ErrorMessage = "Building number must be between 1 and 9000.")]
    [Display(Name = "Building Number")]
    public int BuildingNumber { get; set; }


    [Required(ErrorMessage = "Street is required.")]
    [StringLength(100,
        ErrorMessage = "Street cannot exceed 100 characters.")]
    public string Street { get; set; } = string.Empty;


    [Required(ErrorMessage = "City is required.")]
    [StringLength(100,
        ErrorMessage = "City cannot exceed 100 characters.")]
    public string City { get; set; } = string.Empty;
}