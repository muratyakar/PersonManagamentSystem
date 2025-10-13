using DocumentGroupService.Entities;
using Microsoft.EntityFrameworkCore;

namespace DocumentGroupService.Data
{
    public class DocumentGroupDbContext : DbContext
    {
        public DocumentGroupDbContext(DbContextOptions<DocumentGroupDbContext> options) : base(options) { }

        public DbSet<DocumentGroup> DocumentGroups { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DocumentGroup>().ToTable("BelgeGrups");
            modelBuilder.Entity<DocumentGroup>().HasKey(d => d.Id);
        }
    }
}
