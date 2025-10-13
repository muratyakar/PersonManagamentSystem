using CityService.Entities;
using Microsoft.EntityFrameworkCore;

namespace CityService.Data
{
    public class AppDbContext : DbContext
    {
       public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

       DbSet<City> Cities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<City>().ToTable("Sehir");
            base.OnModelCreating(modelBuilder);
        }
    }
}
