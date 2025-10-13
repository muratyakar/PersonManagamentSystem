using LeaveApprovalService.Entities;
using Microsoft.EntityFrameworkCore;

namespace LeaveApprovalService.Data
{
    public class LeaveApprovalDbContext : DbContext
    {
        public LeaveApprovalDbContext(DbContextOptions<LeaveApprovalDbContext> options) : base(options) { }

        public DbSet<LeaveApprovalFlow> LeaveApprovalFlows { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<LeaveApprovalFlow>().ToTable("IzinOnay");

            modelBuilder.Entity<LeaveApprovalFlow>(entity =>
            {
                entity.HasKey(e => e.Ind);

                entity.Property(e => e.OnayTuru).HasMaxLength(100);
                entity.Property(e => e.OSAdi).HasMaxLength(200);
                entity.Property(e => e.OSAciklama).HasMaxLength(500);

                entity.Property(e => e.Locked).HasDefaultValue(false);
                entity.Property(e => e.Deleted).HasDefaultValue(false);

                entity.Property(e => e.KayK).HasMaxLength(100);
                entity.Property(e => e.DegK).HasMaxLength(100);
            });
        }
    }
}
