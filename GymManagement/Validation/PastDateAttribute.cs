using System.ComponentModel.DataAnnotations;

namespace GymManagement.Validation;

// Date of birth must be in the past (server-side check)
public class PastDateAttribute : ValidationAttribute
{
    public PastDateAttribute() : base("Date of birth must be in the past")
    {
    }

    public override bool IsValid(object? value)
    {
        return value is not DateOnly date || date < DateOnly.FromDateTime(DateTime.Today);
    }
}
