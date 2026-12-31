using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Contexts
{
    public class GymDbContext:DbContext
    {
        public GymDbContext(DbContextOptions options):base(options) 
        {
            
        }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=.;Database=GymManagementDb;Trusted_Connection=True;TrustServerCertificate=True;");
        //}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
          modelBuilder.ApplyConfigurationsFromAssembly(typeof(GymDbContext).Assembly);
        }
       public DbSet<Member> Members { get; set; }
       public DbSet<Trainer> Trainers { get; set; }
       public DbSet<Plan> Plans { get; set; }
       public DbSet<Session> Sessions { get; set; }
       public DbSet<Membership> Memberships { get; set; }

    }
}
