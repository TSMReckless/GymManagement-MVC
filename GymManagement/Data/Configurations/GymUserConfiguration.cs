using GymManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Data.Configurations;

// Rules shared by Member and Trainer (Documentation.docx, section 7).
// Abstract, so ApplyConfigurationsFromAssembly skips it; the concrete
// MemberConfiguration / TrainerConfiguration call it.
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

        // JoinDate (Member) / HireDate (Trainer) = insertion date
        builder.Property(u => u.CreatedAt).HasDefaultValueSql("GETDATE()");

        // Address is stored inside the same table: Address_BuildingNumber, Address_Street, Address_City
        builder.OwnsOne(u => u.Address, address =>
        {
            address.Property(a => a.Street).HasColumnType("varchar(30)");
            address.Property(a => a.City).HasColumnType("varchar(30)");
        });
    }
}
