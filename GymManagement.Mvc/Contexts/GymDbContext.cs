using GymManagement.Mvc.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Mvc.Contexts;

public class GymDbContext : DbContext
{
    public GymDbContext(DbContextOptions<GymDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GymDbContext).Assembly); //Reflection
    }
    
    DbSet<Member>  Members { get; set; }
    DbSet<Trainer>  Trainers { get; set; }
    DbSet<Session>  Sessions { get; set; }
    DbSet<Plan>  Plans { get; set; }
    DbSet<Membership>   Memberships { get; set; }
}