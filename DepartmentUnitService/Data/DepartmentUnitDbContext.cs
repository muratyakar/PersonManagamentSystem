using DepartmentUnitService.Entities;
using Microsoft.EntityFrameworkCore;

namespace DepartmentUnitService.Data
{
    public class DepartmentUnitDbContext : DbContext
    {
        public DepartmentUnitDbContext(DbContextOptions<DepartmentUnitDbContext> options) : base(options) { }

        public DbSet<DepartmentUnit> DepartmentUnits { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DepartmentUnit>().ToTable("DeptBolumBirims");
            base.OnModelCreating(modelBuilder);
        }
    }
}
