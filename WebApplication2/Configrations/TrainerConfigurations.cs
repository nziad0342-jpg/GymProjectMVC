using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication2.Entities;

namespace WebApplication2.Configrations
{
    public class TrainerConfigurations : GymUserConfigurations<Trainer>,IEntityTypeConfiguration<Trainer>
    {
        public void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(T => T.CreatedAt)
                .HasDefaultValueSql("GetDate()");
            base.Configure(builder);
        }
    }
}
