using Microsoft.EntityFrameworkCore;
using SmsApprovalService.Entities;

namespace SmsApprovalService.Data
{
    public class SmsApprovalDbContext : DbContext
    {
        public SmsApprovalDbContext(DbContextOptions<SmsApprovalDbContext> options) : base(options) { }

        public DbSet<SmsApproval> SmsApprovals { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SmsApproval>().ToTable("BelgeOnaySmsPersonels");
        }
    }
}
