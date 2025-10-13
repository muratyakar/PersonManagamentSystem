using AllowanceService.Entities;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace AllowanceService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Allowance> Allowances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Allowance>().ToTable("EkÖdemePersonels");
            base.OnModelCreating(modelBuilder);
        }
    }
}
