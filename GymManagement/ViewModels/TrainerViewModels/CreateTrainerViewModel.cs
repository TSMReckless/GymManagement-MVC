using System.ComponentModel.DataAnnotations;
using GymManagement.Models.Enums;
using GymManagement.Validation;

namespace GymManagement.ViewModels.TrainerViewModels;

// HireDate isn't on the form: the database sets it (CreatedAt = GETDATE())
public class CreateTrainerViewModel
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be 2 to 50 characters")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Enter a valid email address")]
    [StringLength(100)]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Phone is required")]
    [RegularExpression(ValidationPatterns.EgyptianPhone, ErrorMessage = ValidationPatterns.EgyptianPhoneMessage)]
    public string Phone { get; set; } = null!;

    [Required(ErrorMessage = "Date of birth is required")]
    [Display(Name = "Date of birth")]
    [PastDate]
    public DateOnly? DateOfBirth { get; set; }

    [Required(ErrorMessage = "Choose a gender")]
    public Gender? Gender { get; set; }

    // EnumDataType rejects numbers that aren't a real specialty (e.g. a tampered "99")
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
