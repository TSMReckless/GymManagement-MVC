using GymManagement.Models.Enums;

namespace GymManagement.Models;

// HireDate = CreatedAt (set automatically on insert)
public class Trainer : GymUser
{
    public Specialty Specialty { get; set; }

    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}
