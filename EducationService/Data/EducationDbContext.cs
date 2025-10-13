using EducationService.Entities;
using Microsoft.EntityFrameworkCore;

namespace EducationService.Data
{
    public class EducationDbContext : DbContext
    {
        public EducationDbContext(DbContextOptions<EducationDbContext> options) : base(options) { }

        public DbSet<Education> Educations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Education>().ToTable("OkulPersonels");

            modelBuilder.Entity<Education>().HasKey(e => e.Ind);
            modelBuilder.Entity<Education>().Property(e => e.KurumAdi).HasMaxLength(250);
            modelBuilder.Entity<Education>().Property(e => e.Aciklama).HasMaxLength(500);

            base.OnModelCreating(modelBuilder);
        }
    }
}
