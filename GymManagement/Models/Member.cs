namespace GymManagement.Models;

// JoinDate = CreatedAt (set automatically on insert)
public class Member : GymUser
{
    public string? Photo { get; set; }

    public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
}
