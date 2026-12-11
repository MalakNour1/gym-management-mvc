using GymManagement.Mvc.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Mvc.Configurations;

// If we inherited only , In runtime it won't be defines as a configuration class.
// Need to Implement the interface to configure its own properties (not inherited) & to be defined in runtime.
public class MemberConfigurations : GymUserConfigurations<Member> , IEntityTypeConfiguration<Member>
{
    // OOP Warning (Method Hiding)
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.Property(m => m.CreatedAt)
            .HasDefaultValueSql("GETDATE()")
            .HasColumnName("JoinDate");
        
        base.Configure(builder); //execute mine and call parent after it.
    }
}