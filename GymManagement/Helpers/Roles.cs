namespace GymManagement.Helpers;

// Role names used by [Authorize(Roles = ...)] and the seeder, in one place
public static class Roles
{
    public const string SuperAdmin = "SuperAdmin";
    public const string Admin = "Admin";

    public static readonly string[] All = [SuperAdmin, Admin];
}
