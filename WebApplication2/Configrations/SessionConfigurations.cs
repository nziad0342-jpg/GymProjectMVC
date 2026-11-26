using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication2.Entities;

namespace WebApplication2.Configrations
{
    public class SessionConfigurations : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(S => S.CreatedAt)
                .HasDefaultValueSql("GetDate()");
            builder.ToTable(TB =>
            {
                TB.HasCheckConstraint("Ck_Capacity", "Capacity Between 1 And 25");
                TB.HasCheckConstraint("Ck_EndDate", "EndDate > StartDate");
            }); 
        }
    }
}
