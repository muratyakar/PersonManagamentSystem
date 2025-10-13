using Microsoft.EntityFrameworkCore;
using SalaryService.Entities;

namespace SalaryService.Data
{
    public class SalaryDbContext : DbContext
    {
        public SalaryDbContext(DbContextOptions<SalaryDbContext> options) : base(options) { }

        public DbSet<Salary> Salaries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Salary>().ToTable("MaaşPersonels");

            base.OnModelCreating(modelBuilder);
        }
    }
}
