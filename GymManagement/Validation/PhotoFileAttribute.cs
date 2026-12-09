using System.ComponentModel.DataAnnotations;

namespace GymManagement.Validation;

// Optional photo: if a file is sent it must be .jpg / .jpeg / .png and at most 5 MB.
// The real file content (not just the extension) is checked again by AttachmentService.
public class PhotoFileAttribute : ValidationAttribute
{
    public const long MaxBytes = 5 * 1024 * 1024;
    public static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png"];

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is not IFormFile file)
        {
            return ValidationResult.Success;
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            return new ValidationResult("Only JPG or PNG images are allowed");
        }

        if (file.Length == 0 || file.Length > MaxBytes)
        {
            return new ValidationResult("The photo must be smaller than 5 MB");
        }

        return ValidationResult.Success;
    }
}
