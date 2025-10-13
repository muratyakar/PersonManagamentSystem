using Microsoft.EntityFrameworkCore;
using PersonelDebitService.Entities;

namespace PersonelDebitService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<PersonelDebit> PersonelDebit { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PersonelDebit>().ToTable("PersonelZimmet");
        }
    }
}
