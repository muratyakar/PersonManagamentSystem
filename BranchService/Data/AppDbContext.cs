using BranchService.Entities;
using Microsoft.EntityFrameworkCore;

namespace BranchService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Branch> Branches { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Branch>().ToTable("Sube");
            base.OnModelCreating(modelBuilder);
        }
    }
}
