using System.ComponentModel.DataAnnotations;
using GymManagement.Models.Enums;
using GymManagement.Validation;

namespace GymManagement.ViewModels.MemberViewModels;

public class CreateMemberViewModel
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

    // Nullable + [Required] so an empty date fails instead of becoming 0001-01-01
    [Required(ErrorMessage = "Date of birth is required")]
    [Display(Name = "Date of birth")]
    [PastDate]
    public DateOnly? DateOfBirth { get; set; }

    // Nullable + [Required] so "no radio selected" fails
    [Required(ErrorMessage = "Choose a gender")]
    public Gender? Gender { get; set; }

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

    // Optional profile photo
    [PhotoFile]
    public IFormFile? PhotoFile { get; set; }
}
