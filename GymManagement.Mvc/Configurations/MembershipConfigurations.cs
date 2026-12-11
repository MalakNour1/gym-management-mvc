using GymManagement.Mvc.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Mvc.Configurations;

public class MembershipConfigurations : IEntityTypeConfiguration<Membership>
{
    public void Configure(EntityTypeBuilder<Membership> builder)
    {
        builder.HasKey(ms => ms.Id);
        
        builder.Property(ms => ms.CreatedAt)
            .HasDefaultValueSql("GETDATE()"); // can be made once at base entity configuration class
        
        builder.HasOne(ms => ms.Plan)
            .WithMany(p => p.PlanSubscriptions)
            .HasForeignKey(ms => ms.PlanId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.Ignore(ms => ms.Status);
    }
}