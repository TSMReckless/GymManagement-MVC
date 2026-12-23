using GymManagement.Helpers;
using GymManagement.Models;
using Microsoft.AspNetCore.Identity;

namespace GymManagement.Data;

// Creates the roles and the first SuperAdmin on startup.
// The account comes from configuration ("SeedAdmin" section, password in User Secrets),
// never from code, so no password is ever committed.
public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config, ILogger logger)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        if (userManager.Users.Any())
        {
            return;
        }

        var section = config.GetSection("SeedAdmin");
        var email = section["Email"];
        var password = section["Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("No staff account yet and SeedAdmin:Email / SeedAdmin:Password are not set (User Secrets). Nobody can log in.");
            return;
        }

        var admin = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FirstName = section["FirstName"] ?? "Gym",
            LastName = section["LastName"] ?? "Admin",
        };

        var result = await userManager.CreateAsync(admin, password);  // hashes the password
        if (!result.Succeeded)
        {
            logger.LogError("Could not seed the SuperAdmin: {Errors}",
                string.Join("; ", result.Errors.Select(e => e.Description)));
            return;
        }

        await userManager.AddToRoleAsync(admin, Roles.SuperAdmin);
        logger.LogInformation("Seeded SuperAdmin {Email}", email);
    }
}
