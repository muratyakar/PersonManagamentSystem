using ForeignLanguageService.Entities;
using Microsoft.EntityFrameworkCore;

namespace ForeignLanguageService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<ForeignLanguage> ForeignLanguages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ForeignLanguage>().ToTable("YabancıDil");
            base.OnModelCreating(modelBuilder);
        }
    }
}
