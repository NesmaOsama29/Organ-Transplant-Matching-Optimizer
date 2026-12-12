using Microsoft.EntityFrameworkCore;
using OrganMatcher.Models;

namespace OrganMacher.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Donor> Donors => Set<Donor>();
        public DbSet<Recipient> Recipients => Set<Recipient>();
        public DbSet<Hospital> Hospitals => Set<Hospital>();
        public DbSet<Road> Roads => Set<Road>();


        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<Road>().HasKey(r => new { r.FromHospitalId, r.ToHospitalId });

            b.Entity<Hospital>().Property(h => h.Id).ValueGeneratedNever();
            b.Entity<Recipient>().Property(r => r.Id).ValueGeneratedNever();
            // Donor stays auto-generated, so new donors from POST /api/Donors get an Id automatically
        }
    }
}

    