using LeaveEntitlementService.Entities;
using Microsoft.EntityFrameworkCore;

namespace LeaveEntitlementService.Data
{
    public class LeaveEntitlementDbContext : DbContext
    {
        public LeaveEntitlementDbContext(DbContextOptions<LeaveEntitlementDbContext> options) : base(options) { }

        public DbSet<LeaveEntitlement> LeaveEntitlements { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LeaveEntitlement>().ToTable("IzinHakedis");

            modelBuilder.Entity<LeaveEntitlement>()
                 .HasKey(e => e.Ind);

            modelBuilder.Entity<LeaveEntitlement>()
                .Property(e => e.Ind)
                .ValueGeneratedNever();

            base.OnModelCreating(modelBuilder);
        }
    }
}
