using Microsoft.EntityFrameworkCore;
using PaymentTypeService.Entities;

namespace PaymentTypeService.Data
{
    public class PaymentDbContext : DbContext
    {
        public PaymentDbContext(DbContextOptions<PaymentDbContext> options) : base(options) { }

        public DbSet<ExtraPaymentType> ExtraPaymentTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ExtraPaymentType>().ToTable("EkOdemeTurs");
            base.OnModelCreating(modelBuilder);
        }
       
    }
}
