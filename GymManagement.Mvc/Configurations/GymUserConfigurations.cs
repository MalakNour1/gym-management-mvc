using GymManagement.Mvc.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Mvc.Configurations;

//  class GymUserConfigurations : IEntityTypeConfiguration<GymUser>  <GymUser> will be in db
// Need to make it generic and whoever inherit from it specify type
public class GymUserConfigurations<T> : IEntityTypeConfiguration<T>
    where T : GymUser
{
    public void Configure(EntityTypeBuilder<T> builder)
    {
        builder.Property(x => x.Name)
            .HasColumnType("varchar")
            .HasMaxLength(50);
        
        builder.Property(x => x.Phone)
            .HasColumnType("varchar")
            .HasMaxLength(11); // if input > 11 truncate 
        
        builder.HasIndex(x => x.Phone).IsUnique();
        builder.HasIndex(x => x.Email).IsUnique();
        
        builder.ComplexProperty(x => x.Address);

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("Email_FormatCheck", "Email like '_%@_%._%'");
            t.HasCheckConstraint
                ("Phone_FormatCheck", "Len(Phone) = 11 " // if input > 11 Error
                                      + "And (Phone like '010%' or Phone like '011%' or Phone like '012%' or Phone like '015%')");  
            
        });
    }
}