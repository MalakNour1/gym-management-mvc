using GymManagement.Mvc.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Mvc.Configurations;

public class SessionConfigurations : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.Property(s => s.CreatedAt)
            .HasDefaultValueSql("GETDATE()");

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("Session_CapacityCheck", "Capacity between 1 AND 25");
            t.HasCheckConstraint("Session_StartEndCheck", "EndDate > StartDate");
        });
        
        builder
            .HasOne(s => s.Trainer)
            .WithMany(t => t.Sessions)
            .OnDelete(DeleteBehavior.Restrict); // No Action in RAM 
    }
}