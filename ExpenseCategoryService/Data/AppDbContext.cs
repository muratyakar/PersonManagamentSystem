using ExpenseCategoryService.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseCategoryService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<ExpenseCategory> ExpenseCategories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ExpenseCategory>().ToTable("FisKategory");
        }
    }
}
