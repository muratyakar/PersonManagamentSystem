using CompanyDocumentService.Entities;
using Microsoft.EntityFrameworkCore;

namespace CompanyDocumentService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<CompanyDocument> CompanyDocuments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CompanyDocument>().ToTable("FirmaBelges");
        }
    }
}
