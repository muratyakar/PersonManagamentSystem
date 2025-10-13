using Microsoft.EntityFrameworkCore;
using SmsService.Entities;

namespace SmsService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Sms> Smss { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Sms>().ToTable("Sms");
            base.OnModelCreating(modelBuilder);
        }
    }
}
