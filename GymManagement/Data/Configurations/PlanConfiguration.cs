using GymManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Data.Configurations;

public class PlanConfiguration : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.Property(p => p.Name).HasColumnType("varchar(50)");
        builder.Property(p => p.Description).HasColumnType("varchar(200)");
        builder.Property(p => p.Price).HasPrecision(10, 2);
        builder.Property(p => p.CreatedAt).HasDefaultValueSql("GETDATE()");

        builder.ToTable(t =>
            t.HasCheckConstraint("CK_Plan_DurationDays", "DurationDays BETWEEN 1 AND 365"));
    }
}
