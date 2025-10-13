using CompensationService.Entities;
using Microsoft.EntityFrameworkCore;

namespace CompensationService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Compensation> Compensations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Compensation>().ToTable("PersonelTelafi");
            base.OnModelCreating(modelBuilder);
        }
    }
}
