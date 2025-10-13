using DocumentControlService.Entities;
using Microsoft.EntityFrameworkCore;

namespace DocumentControlService.Data
{
    public class DocumentControlDbContext : DbContext
    {
        public DocumentControlDbContext(DbContextOptions<DocumentControlDbContext> options) : base(options) { }

        public DbSet<DocumentControl> DocumentControls { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DocumentControl>().ToTable("BelgeKontrolPersonels");

            modelBuilder.Entity<DocumentControl>().HasKey(dc => dc.Id);

            modelBuilder.Entity<DocumentControl>().Property(dc => dc.Description).HasMaxLength(500);
            modelBuilder.Entity<DocumentControl>().Property(dc => dc.ImagePath).HasMaxLength(250);
        }
    }
}
