using Microsoft.EntityFrameworkCore;
using WebApplication2.Entities;

namespace WebApplication2.Configrations
{
    public class PlanConfigurations : IEntityTypeConfiguration<Plan>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Plan> builder)
        {
            builder.Property(P => P.CreatedAt)
                .HasDefaultValueSql("GetDdate()");
            builder.ToTable(TB =>
            {
                TB.HasCheckConstraint("Ck_DurationDays", "DurationDays Between 1 And 365");
            });
        }
    }
}
