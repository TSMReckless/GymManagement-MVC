using GymManagement.ViewModels.MembershipViewModels;

namespace GymManagement.ViewModels;

// Numbers and lists shown on Home/Index (the dashboard)
public class DashboardViewModel
{
    public int MemberCount { get; set; }
    public int TrainerCount { get; set; }
    public int PlanCount { get; set; }
    public int ActivePlanCount { get; set; }
    public int ActiveMembershipCount { get; set; }
    public int UpcomingMembershipCount { get; set; }

    // Active memberships that end within a week
    public int ExpiringSoonCount { get; set; }

    // Running and upcoming memberships, soonest to end first
    public IReadOnlyList<MembershipViewModel> CurrentMemberships { get; set; } = [];
}
