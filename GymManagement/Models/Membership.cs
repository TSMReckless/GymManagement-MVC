namespace GymManagement.Models;

// A member's subscription to a plan
public class Membership : BaseEntity
{
    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;

    public int PlanId { get; set; }
    public Plan Plan { get; set; } = null!;

    // Default = insertion date (GETDATE())
    public DateTime StartDate { get; set; }

    // StartDate + Plan.DurationDays, set when the membership is created
    public DateTime EndDate { get; set; }

    // Computed, not stored (get-only properties are not mapped by EF)
    public string Status => EndDate > DateTime.Now ? "Active" : "Expired";
}
