using Assignment_MVC5.Configurations;
using Assignment_MVC5.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment_MVC5.Data
{
    public class GymDbContext : DbContext
    {
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {
        }

        // Session 03 slide 16 showed this parameterless constructor path.
        // ERROR: GymDbContext has no parameterless constructor after DI, and
        // new GymDbContext() would not receive DbContextOptions from AddDbContext.
        // public GymDbContext() { }

        public DbSet<Member> Members { get; set; }

        public DbSet<Trainer> Trainers { get; set; }

        public DbSet<Plan> Plans { get; set; }

        public DbSet<Session> Sessions { get; set; }

        public DbSet<Membership> Memberships { get; set; }

        // Session 03 slide 19 ❌ hard-coded settings:
        // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //     => optionsBuilder.UseSqlServer("Server=.;Database=GymDb;...");
        // ERROR if left as the only configuration: connection string lives in C#,
        // and with AddDbContext the options already come from appsettings.json.

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new MemberConfiguration());
            modelBuilder.ApplyConfiguration(new TrainerConfiguration());
            modelBuilder.ApplyConfiguration(new PlanConfiguration());
            modelBuilder.ApplyConfiguration(new SessionConfiguration());
            modelBuilder.ApplyConfiguration(new MembershipConfiguration());
        }
    }
}
