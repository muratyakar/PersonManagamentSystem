using Microsoft.EntityFrameworkCore;
using SmsSettingsService.Entities;

namespace SmsSettingsService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<SmsSetting> SmsSettings { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SmsSetting>().ToTable("SmsAyarlar");
            base.OnModelCreating(modelBuilder);
        }
    }

}
