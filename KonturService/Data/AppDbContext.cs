using KonturService.Entities;
using Microsoft.EntityFrameworkCore;

namespace KonturService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Kontur> Konturs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Kontur>().ToTable("Konturs");
            base.OnModelCreating(modelBuilder);
        }
    }
}
