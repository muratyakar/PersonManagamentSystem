using Microsoft.EntityFrameworkCore;
using WorkScheduleService.Entities;

namespace WorkScheduleService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<WorkSchedule> WorkSchedules { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WorkSchedule>().ToTable("CalısmaTakvimi");
            base.OnModelCreating(modelBuilder);
        }
    }
}
