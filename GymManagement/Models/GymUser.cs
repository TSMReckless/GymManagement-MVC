using GymManagement.Models.Enums;

namespace GymManagement.Models;

// Shared fields of Member and Trainer. It is NOT a table:
// each subclass gets its own table with all these columns.
public abstract class GymUser : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public Address Address { get; set; } = null!;
}
