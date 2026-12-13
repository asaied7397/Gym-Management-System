using System.ComponentModel.DataAnnotations;
using GymManagementSystem.Data.Enums;

namespace GymManagementSystem.Web.ViewModels
{
    public class CreateMemberViewModel
    {
        [Required(ErrorMessage = "Profile picture is required.")]
        [Display(Name = "Profile Picture")]
        public IFormFile? ProfilePicture { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces.")]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "Email is required.")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage = "Phone number is required.")]
        [RegularExpression(@"^\+?[0-9]{10,15}$", ErrorMessage = "Invalid phone number.")]
        [DataType(DataType.PhoneNumber)]
        public string Phone { get; set; } = string.Empty;
        [Required(ErrorMessage = "Gender is required.")]
        [EnumDataType(typeof(Gender), ErrorMessage = "Invalid gender.")]
        public string Gender { get; set; } = string.Empty;
        [Required(ErrorMessage = "Date of birth is required.")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        [Display(Name = "Date of Birth")]
        public DateOnly DateOfBirth { get; set; }
        [Required(ErrorMessage = "Building number is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Building number must be a positive integer.")]
        [Display(Name = "Building Number")]
        public int BuildingNumber { get; set; }
        [Required(ErrorMessage = "Street is required.")]
        [StringLength(100, ErrorMessage = "Street cannot exceed 100 characters.")]
        [Display(Name = "Street")]
        public string Street { get; set; } = string.Empty;
        [Required(ErrorMessage = "City is required.")]
        [StringLength(100, ErrorMessage = "City cannot exceed 100 characters.")]
        [Display(Name = "City")]
        public string City { get; set; } = string.Empty;
    }
}