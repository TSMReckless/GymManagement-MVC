using GymManagement.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Data;

// IdentityDbContext adds the AspNet* tables (users, roles, claims, logins, tokens)
public class GymDbContext : IdentityDbContext<ApplicationUser>
{
    // The options (provider + connection string) come from Program.cs
    // through dependency injection (AddDbContext)
    public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
    {
    }

    public DbSet<Member> Members { get; set; }
    public DbSet<Trainer> Trainers { get; set; }
    public DbSet<Plan> Plans { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<Membership> Memberships { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Must run first: it configures the Identity tables
        base.OnModelCreating(modelBuilder);

        // Picks up every IEntityTypeConfiguration class in Data/Configurations
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GymDbContext).Assembly);
    }
}
