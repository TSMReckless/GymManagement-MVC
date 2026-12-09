using GymManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Data.Configurations;

// Shared rules for Member and Trainer. Abstract so it's skipped by
// ApplyConfigurationsFromAssembly; the concrete configs call it.
public abstract class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
{
    public virtual void Configure(EntityTypeBuilder<T> builder)
    {
        builder.Property(u => u.Name).HasColumnType("varchar(50)");

        builder.Property(u => u.Email).HasColumnType("varchar(100)");
        builder.HasIndex(u => u.Email).IsUnique();

        builder.Property(u => u.Phone).HasColumnType("varchar(11)");
        builder.HasIndex(u => u.Phone).IsUnique();

        builder.ToTable(t =>
        {
            // Egyptian mobile: 010 / 011 / 012 / 015 + 8 digits
            t.HasCheckConstraint($"CK_{typeof(T).Name}_Phone",
                "Phone LIKE '01[0125]________' AND Phone NOT LIKE '%[^0-9]%'");
            t.HasCheckConstraint($"CK_{typeof(T).Name}_Email", "Email LIKE '_%@_%._%'");
        });

        builder.Property(u => u.CreatedAt).HasDefaultValueSql("GETDATE()");

        builder.OwnsOne(u => u.Address, address =>
        {
            address.Property(a => a.Street).HasColumnType("varchar(30)");
            address.Property(a => a.City).HasColumnType("varchar(30)");
        });
    }
}
