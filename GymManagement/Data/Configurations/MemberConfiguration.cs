using GymManagement.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Data.Configurations;

public class MemberConfiguration : GymUserConfiguration<Member>
{
    public override void Configure(EntityTypeBuilder<Member> builder)
    {
        base.Configure(builder);
    }
}
