using CourseAssignmentService.Entities;
using Microsoft.EntityFrameworkCore;

namespace CourseAssignmentService.Data
{
    public class CourseAssignmentDbContext : DbContext
    {
        public CourseAssignmentDbContext(DbContextOptions<CourseAssignmentDbContext> options) : base(options) { }

        public DbSet<CourseAssignment> CourseAssignments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CourseAssignment>().ToTable("KursPersonels");
            modelBuilder.Entity<CourseAssignment>().HasKey(x => x.Id);
        }
    }
}
