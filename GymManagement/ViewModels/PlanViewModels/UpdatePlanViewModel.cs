using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels.PlanViewModels;

// Only the fields the Edit form is allowed to change.
// Id, IsActive, CreatedAt... are not here, so a user can't "overpost" them.
public class UpdatePlanViewModel
{
    // Display only (readonly input); the service never saves it
    [Display(Name = "Plan name")]
    public string PlanName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Description must be 5 to 200 characters")]
    public string Description { get; set; } = null!;

    [Display(Name = "Duration")]
    [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days")]
    public int DurationDays { get; set; }

    [Range(1, 100000, ErrorMessage = "Price must be between 1 and 100,000 EGP")]
    public decimal Price { get; set; }
}
