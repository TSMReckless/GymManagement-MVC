namespace GymManagement.ViewModels.MembershipViewModels;

// What the Memberships page (Index) shows for one membership.
// Names come from the Members and Plans tables (Include in the repository).
public class MembershipViewModel
{
    public int Id { get; set; }                       // for the Cancel button
    public int MemberId { get; set; }                 // member name links to Member/Details
    public string MemberName { get; set; } = null!;
    public string PlanName { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = null!;       // Active / Upcoming / Expired

    // Days from now until EndDate: any part of a day counts as a day, never below 0
    public int RemainingDays => Math.Max(0, (int)Math.Ceiling((EndDate - DateTime.Now).TotalDays));
}
