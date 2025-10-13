using Microsoft.EntityFrameworkCore;
using SmsDetailService.Entities;

namespace SmsDetailService.Data
{
    public class SmsDetailDbContext : DbContext
    {
        public SmsDetailDbContext(DbContextOptions<SmsDetailDbContext> context) : base(context) { }

        public DbSet<SmsDetail> SmsDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SmsDetail>().ToTable("SmsDetayPersonels");
            base.OnModelCreating(modelBuilder);
        }
    }
}
