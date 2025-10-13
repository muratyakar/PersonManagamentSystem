using LoginService.Entities;
using Microsoft.EntityFrameworkCore;

namespace LoginService.Data
{
    public class LoginDbContext : DbContext
    {
        public LoginDbContext(DbContextOptions<LoginDbContext> options) : base(options) { }

        public DbSet<Login> Logins { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Login>(entity =>
            {
                entity.ToTable("Logins");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired();
                entity.Property(e => e.UserId);
                entity.Property(e => e.FullName).HasMaxLength(200);
                entity.Property(e => e.Role).HasMaxLength(100);
                entity.Property(e => e.Username).HasMaxLength(100);
                entity.Property(e => e.Domain).HasMaxLength(100);
                entity.Property(e => e.LoginTime);
                entity.Property(e => e.LastActivityTime);
                entity.Property(e => e.LogoutTime);
                entity.Property(e => e.Data);
                entity.Property(e => e.Verification);
            });
        }
    }
}
