using GymManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Data.Configurations;

public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
{
    public void Configure(EntityTypeBuilder<Membership> builder)
    {
        builder.Property(m => m.CreatedAt).HasDefaultValueSql("GETDATE()");

        // Membership start = insertion date
        builder.Property(m => m.StartDate).HasDefaultValueSql("GETDATE()");

        builder.HasOne(m => m.Member)
               .WithMany(mem => mem.Memberships)
               .HasForeignKey(m => m.MemberId);

        builder.HasOne(m => m.Plan)
               .WithMany(p => p.Memberships)
               .HasForeignKey(m => m.PlanId);
    }
}
