namespace GymManagement.ViewModels.MembershipViewModels;

// One option in the Plan dropdown of the New membership form (active plans only)
public class PlanSelectListViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int DurationDays { get; set; }   // shown next to the name: "Basic (30 days)"
}
