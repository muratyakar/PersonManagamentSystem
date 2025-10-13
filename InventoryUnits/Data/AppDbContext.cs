using InventoryUnit.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventoryUnit.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<InventoryUnits> InventoryUnits { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<InventoryUnits>().ToTable("EnvanterBirims");
            modelBuilder.Entity<InventoryUnits>().HasKey(x => x.Ind);
        }
    }
}
