using System.ComponentModel.DataAnnotations;
using GymManagement.Validation;

namespace GymManagement.ViewModels.MembershipViewModels;

// The New membership form: only member, plan and start date.
// EndDate is not here: the service calculates it from the plan (StartDate + DurationDays),
// so a user can't "overpost" an end date or a status.
public class CreateMembershipViewModel
{
    // int? so an empty choice is null and [Required] catches it (a plain int would be 0 and pass)
    [Required(ErrorMessage = "Choose a member")]
    [Display(Name = "Member")]
    public int? MemberId { get; set; }

    [Required(ErrorMessage = "Choose a plan")]
    [Display(Name = "Plan")]
    public int? PlanId { get; set; }

    // Optional: empty = today. A later date makes the membership "upcoming".
    [Display(Name = "Start date")]
    [DataType(DataType.Date)]
    [TodayOrLater]
    public DateTime? StartDate { get; set; } = DateTime.Today;
}
