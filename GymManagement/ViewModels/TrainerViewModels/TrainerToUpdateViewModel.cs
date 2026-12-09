using System.ComponentModel.DataAnnotations;
using GymManagement.Models.Enums;
using GymManagement.Validation;

namespace GymManagement.ViewModels.TrainerViewModels;

// Only email, phone, specialty and address can change.
// Name is display only (hidden input): the service never copies it back.
public class TrainerToUpdateViewModel
{
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Enter a valid email address")]
    [StringLength(100)]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Phone is required")]
    [RegularExpression(ValidationPatterns.EgyptianPhone, ErrorMessage = ValidationPatterns.EgyptianPhoneMessage)]
    public string Phone { get; set; } = null!;

    [Required(ErrorMessage = "Choose a specialty")]
    [EnumDataType(typeof(Specialty), ErrorMessage = "Choose a specialty")]
    public Specialty? Specialty { get; set; }

    [Display(Name = "Building number")]
    [Range(1, 9000, ErrorMessage = "Building number must be between 1 and 9000")]
    public int BuildingNumber { get; set; }

    [Required(ErrorMessage = "Street is required")]
    [StringLength(30)]
    [RegularExpression(ValidationPatterns.AddressText, ErrorMessage = ValidationPatterns.AddressTextMessage)]
    public string Street { get; set; } = null!;

    [Required(ErrorMessage = "City is required")]
    [StringLength(30)]
    [RegularExpression(ValidationPatterns.AddressText, ErrorMessage = ValidationPatterns.AddressTextMessage)]
    public string City { get; set; } = null!;
}
