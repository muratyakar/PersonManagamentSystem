using DriverLicenseService.Entities;
using Microsoft.EntityFrameworkCore;

namespace DriverLicenseService.Data
{
    public class DriverLicenseDbContext : DbContext
    {
       public DriverLicenseDbContext(DbContextOptions<DriverLicenseDbContext> options) : base(options) { }

       public DbSet<DriverLicense> DriverLicenses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DriverLicense>().ToTable("EhliyetPersonels");

            modelBuilder.Entity<DriverLicense>().HasKey(x => x.Id);
            modelBuilder.Entity<DriverLicense>().Property(x => x.LicenseClass)
                .IsRequired()
                .HasMaxLength(10);

            modelBuilder.Entity<DriverLicense>().Property(x => x.Description)
                .HasMaxLength(250);

            base.OnModelCreating(modelBuilder);
        }
    }
}
