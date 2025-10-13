using DocumentControlTypeService.Entities;
using Microsoft.EntityFrameworkCore;

namespace DocumentControlTypeService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<DocumentControlType> DocumentControlTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DocumentControlType>().ToTable("BelgeKontrolTipi");
            base.OnModelCreating(modelBuilder);
        }
    }
}
