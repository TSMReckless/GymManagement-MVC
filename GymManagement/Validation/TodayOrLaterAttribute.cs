using System.ComponentModel.DataAnnotations;

namespace GymManagement.Validation;

// A start date can't be in the past (an empty date is allowed: the service uses today).
// IsValid runs on every request, so DateTime.Today is the real "today", not a fixed value.
// MembershipService checks this again, because the form can be bypassed.
public class TodayOrLaterAttribute : ValidationAttribute
{
    public TodayOrLaterAttribute() : base("Start date can't be in the past")
    {
    }

    public override bool IsValid(object? value)
    {
        return value is not DateTime date || date.Date >= DateTime.Today;
    }
}
