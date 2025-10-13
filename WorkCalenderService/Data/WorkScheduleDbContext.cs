using Microsoft.EntityFrameworkCore;
using PersonWorkScheduleService.Entities;

namespace PersonWorkScheduleService.Data
{
    public class WorkScheduleDbContext : DbContext
    {
        public WorkScheduleDbContext(DbContextOptions<WorkScheduleDbContext> options) : base(options) { }

        public DbSet<WorkSchedule> WorkSchedules { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WorkSchedule>().ToTable("CalısmaTakvPersonels");

            base.OnModelCreating(modelBuilder);
        }
    }
}
