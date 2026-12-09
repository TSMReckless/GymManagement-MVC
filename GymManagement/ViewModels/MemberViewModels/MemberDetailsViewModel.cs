namespace GymManagement.ViewModels.MemberViewModels;

public class MemberDetailsViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Gender { get; set; } = null!;
    public string? Photo { get; set; }
    public string DateOfBirth { get; set; } = null!;
    public string Address { get; set; } = null!;

    // Current membership: all null when the member has none
    public string? PlanName { get; set; }
    public string? MembershipStatus { get; set; }
    public string? MembershipStartDate { get; set; }
    public string? MembershipEndDate { get; set; }
}
