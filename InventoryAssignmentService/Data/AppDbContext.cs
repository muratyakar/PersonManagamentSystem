using InventoryAssignmentService.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventoryAssignmentService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<InventoryAssignment> InventoryAssignments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<InventoryAssignment>().ToTable("ZimmetEnvanters");
            base.OnModelCreating(modelBuilder);
        }
    }
}
