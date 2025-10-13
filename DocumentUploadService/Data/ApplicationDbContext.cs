using DocumentUploadService.Entities;
using Microsoft.EntityFrameworkCore;

namespace DocumentUploadService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<DocumentUpload> DocumentUploads {  get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DocumentUpload>().ToTable("BelgeYukleyıs");
        }
    }
}
