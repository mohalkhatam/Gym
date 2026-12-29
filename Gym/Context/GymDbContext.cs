using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Gym.Auth;
using Gym.Entities;
using System.Reflection;
namespace Gym.Context
{
    public class GymDbContext : IdentityDbContext<ApplicationUser>
    {
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public DbSet<Trainer> Trainer { get; set; }
        public DbSet<Session> Session { get; set; }
        public DbSet<Member> Member { get; set; }
        public DbSet<Plan> Plan { get; set; }
        public DbSet<MemberShip> MemberShip { get; set; }

    }
    
}
