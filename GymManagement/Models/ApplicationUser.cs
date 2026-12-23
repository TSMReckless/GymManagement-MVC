using Microsoft.AspNetCore.Identity;

namespace GymManagement.Models;

// A staff account that can log in (Identity table AspNetUsers).
// Not the same as GymUser: members and trainers are gym data, not logins.
public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
}
