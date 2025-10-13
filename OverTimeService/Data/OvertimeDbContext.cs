using Microsoft.EntityFrameworkCore;
using OvertimeService.Entities;

namespace OvertimeService.Data
{
    public class OvertimeDbContext  :DbContext
    {
        public OvertimeDbContext(DbContextOptions<OvertimeDbContext> options) : base(options) { }

        public DbSet<Overtime> Overtimes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Overtime>().ToTable("FazlaMesaiPersonels");

            modelBuilder.Entity<Overtime>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.CompanyId).IsRequired();
                entity.Property(e => e.PersonelId).IsRequired();
                entity.Property(e => e.OvertimeStart).IsRequired();
                entity.Property(e => e.OvertimeEnd).IsRequired();
                entity.Property(e => e.Type).HasConversion<int>();

                entity.Property(e => e.TotalHours).HasColumnType("float");
                entity.Property(e => e.TotalMinutes).HasColumnType("int");

                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.IsDeleted).HasDefaultValue(false);
                entity.Property(e => e.IsApproved).HasDefaultValue(false);
                entity.Property(e => e.IsRejected).HasDefaultValue(false);
            });
        }
    }
}
