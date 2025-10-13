using DocumentDataService.Entities;
using Microsoft.EntityFrameworkCore;

namespace DocumentDataService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<DocumentData> DocumentDatas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DocumentData>().ToTable("BelgeVeris");
            base.OnModelCreating(modelBuilder);
        }
    }
}
