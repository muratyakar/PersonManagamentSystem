using ExpenseReceiptService.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseReceiptService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<ExpenseReceipt> ExpenseReceipts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ExpenseReceipt>().ToTable("Fis");
        }
    }
}
