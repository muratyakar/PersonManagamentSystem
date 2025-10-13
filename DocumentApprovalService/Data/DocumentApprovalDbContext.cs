using DocumentApprovalService.Entities;
using Microsoft.EntityFrameworkCore;

namespace DocumentApprovalService.Data
{
    public class DocumentApprovalDbContext : DbContext
    {
        public DocumentApprovalDbContext(DbContextOptions<DocumentApprovalDbContext> options) : base(options) { }
        
        public DbSet<DocumentApproval> DocumentApprovals { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DocumentApproval>().ToTable("BelgeOnayPersonels");
        }
    }
}
