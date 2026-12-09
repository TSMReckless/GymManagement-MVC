using System.Text.Json;
using GymManagement.Models;

namespace GymManagement.Data;

// Fills empty lookup tables from the JSON files in Data/SeedData
public static class DbSeeder
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public static void Seed(GymDbContext context, ILogger logger)
    {
        SeedPlans(context, logger);
    }

    private static void SeedPlans(GymDbContext context, ILogger logger)
    {
        // Runs on every start, so it must do nothing once plans exist (no duplicates)
        if (context.Plans.Any())
        {
            return;
        }

        // The file is copied next to the .dll (CopyToOutputDirectory in the .csproj)
        var path = Path.Combine(AppContext.BaseDirectory, "Data", "SeedData", "plans.json");
        if (!File.Exists(path))
        {
            logger.LogWarning("Plans seed file not found: {Path}", path);
            return;
        }

        var plans = JsonSerializer.Deserialize<List<Plan>>(File.ReadAllText(path), JsonOptions) ?? [];

        // Same rules as the database: duration 1–365 days, price above zero
        var valid = plans
            .Where(p => !string.IsNullOrWhiteSpace(p.Name) && p.DurationDays is >= 1 and <= 365 && p.Price > 0)
            .ToList();

        if (valid.Count != plans.Count)
        {
            logger.LogWarning("Skipped {Count} invalid plan(s) in plans.json", plans.Count - valid.Count);
        }

        context.Plans.AddRange(valid);
        context.SaveChanges();
        logger.LogInformation("Seeded {Count} plans", valid.Count);
    }
}
