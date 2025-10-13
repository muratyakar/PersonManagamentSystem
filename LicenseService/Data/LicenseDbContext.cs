using LicenseService.Entities;
using Microsoft.EntityFrameworkCore;

namespace LicenseService.Data
{
    public class LicenseDbContext : DbContext
    {
        public LicenseDbContext(DbContextOptions<LicenseDbContext> options) : base(options) { }

        public DbSet<License> Licenses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<License>().ToTable("Ehliyet");
            base.OnModelCreating(modelBuilder);
        }
    }
}
