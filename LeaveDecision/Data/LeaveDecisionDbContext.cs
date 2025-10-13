using LeaveDecisionService.Entities;
using Microsoft.EntityFrameworkCore;

namespace LeaveDecisionService.Data
{
    public class LeaveDecisionDbContext : DbContext
    {
        public LeaveDecisionDbContext(DbContextOptions<LeaveDecisionDbContext> options) : base(options) { }

        public DbSet<LeaveDecision> LeaveDecisions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LeaveDecision>().ToTable("Pozisyons");
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<LeaveDecision>(entity =>
            {
                entity.HasKey(e => e.Ind);
            });
        }
    
    }
}
