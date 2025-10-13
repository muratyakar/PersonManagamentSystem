using CompanyUserService.Entities;
using Microsoft.EntityFrameworkCore;

namespace CompanyUserService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<CompanyUser> CompanyUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CompanyUser>().ToTable("FirmaUsers");
        }
    }
}
