using DocumentControlListService.Entities;
using Microsoft.EntityFrameworkCore;

namespace DocumentControlListService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<DocumentControlList> DocumentControlLists { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DocumentControlList>().ToTable("BelgeKontrolLists");
            base.OnModelCreating(modelBuilder);
        }
    }
}
