using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication2.Entities;

namespace WebApplication2.Configrations
{
    public class MemberShipCinfigurations : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.Property(M => M.CreatedAt)
                .HasDefaultValueSql("GetDate()");
            builder.HasOne(M=>M.Plan)
                .WithMany(P=>P.MemberShips)
                .HasForeignKey(M=>M.PlanId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
