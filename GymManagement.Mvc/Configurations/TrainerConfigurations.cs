using GymManagement.Mvc.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Mvc.Configurations;

public class TrainerConfigurations : GymUserConfigurations<Trainer>,IEntityTypeConfiguration<Trainer>
{
    public void Configure(EntityTypeBuilder<Trainer> builder)
    {
        builder.Property(t => t.CreatedAt)
            .HasDefaultValueSql("GETDATE()");
        
        base.Configure(builder);
    }
}