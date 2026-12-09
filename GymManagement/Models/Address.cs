namespace GymManagement.Models;

// Owned type: no table of its own, stored as Address_* columns
// inside the Members and Trainers tables
public class Address
{
    public int BuildingNumber { get; set; }
    public string Street { get; set; } = null!;
    public string City { get; set; } = null!;
}
