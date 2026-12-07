using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication2.Entities;

namespace WebApplication2.Configrations
{
    public class MemberConfigurations : GymUserConfigurations<Member>, IEntityTypeConfiguration<Member>
    {
      public void Configure(EntityTypeBuilder<Member> builder)
        {
            base.Configure(builder);
            builder.Property(M => M.CreatedAt)
                .HasDefaultValueSql("GetDate()")
                .HasColumnName("JoinDate");
        }
    }
}
