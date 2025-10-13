using LicenseDocumentService.Entities;
using Microsoft.EntityFrameworkCore;

namespace LicenseDocumentService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<LicenseDocument> LicenseDocuments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<LicenseDocument>().ToTable("OlusanBelgePersonels");
            modelBuilder.Entity<LicenseDocument>().HasKey(e => e.Id);
            modelBuilder.Entity<LicenseDocument>().Property(e => e.FilePath).HasMaxLength(255);
        }
    }
}
