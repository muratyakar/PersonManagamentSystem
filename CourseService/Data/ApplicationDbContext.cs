using CourseService.Entities;
using Microsoft.EntityFrameworkCore;

namespace CourseService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Course> Courses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course>().ToTable("Kurs");
            base.OnModelCreating(modelBuilder);
        }
    }
}
