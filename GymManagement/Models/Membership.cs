namespace GymManagement.Models;

public class Membership : BaseEntity
{
    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;

    public int PlanId { get; set; }
    public Plan Plan { get; set; } = null!;

    public DateTime StartDate { get; set; }

    // StartDate + Plan.DurationDays
    public DateTime EndDate { get; set; }

    // Computed, not stored
    public string Status => EndDate > DateTime.Now ? "Active" : "Expired";
}
