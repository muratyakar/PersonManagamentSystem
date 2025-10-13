using DebitService.Entities;
using Microsoft.EntityFrameworkCore;

namespace DebitService.Data
{
    public class DebitDbContext : DbContext
    {
        public DebitDbContext(DbContextOptions<DebitDbContext> options) : base(options) { }

        public DbSet<Debit> Debits { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Debit>().ToTable("ZimmetPersonels");

            modelBuilder.Entity<Debit>()
                .HasKey(d => d.Id);

            modelBuilder.Entity<Debit>()
                .Property(d => d.Code)
                .IsRequired();

            base.OnModelCreating(modelBuilder);
        }
    }
}
