using ManagerUnitService.Entities;
using Microsoft.EntityFrameworkCore;

namespace ManagerUnitService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<ManagerUnit> ManagerUnits { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ManagerUnit>().ToTable("YoneticiBirims");
            base.OnModelCreating(modelBuilder);
        }
    }
}
