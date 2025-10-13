using CompanyService.Entities;
using Microsoft.EntityFrameworkCore;

namespace CompanyService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Firm> Firms { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Firm>().ToTable("Firmas");
            base.OnModelCreating(modelBuilder);
        }
    }
}
