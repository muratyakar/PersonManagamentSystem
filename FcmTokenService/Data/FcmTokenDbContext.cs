using FcmTokenService.Entities;
using Microsoft.EntityFrameworkCore;

namespace FcmTokenService.Data
{
    public class FcmTokenDbContext : DbContext
    {
        public FcmTokenDbContext(DbContextOptions<FcmTokenDbContext> options) : base(options) { }

        public DbSet<FcmToken> FcmTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<FcmToken>().ToTable("FcmTokenPersonel");
        }
    }
}
