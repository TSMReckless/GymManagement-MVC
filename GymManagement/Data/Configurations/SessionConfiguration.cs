using GymManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Data.Configurations;

public class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.Property(s => s.Description).HasColumnType("varchar(200)");
        builder.Property(s => s.CreatedAt).HasDefaultValueSql("GETDATE()");

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Session_Capacity", "Capacity BETWEEN 1 AND 25");
            t.HasCheckConstraint("CK_Session_EndDate", "EndDate > StartDate");
        });

        // One trainer conducts many sessions
        builder.HasOne(s => s.Trainer)
               .WithMany(t => t.Sessions)
               .HasForeignKey(s => s.TrainerId);
    }
}
