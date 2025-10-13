using LanguageSkillService.Entities;
using Microsoft.EntityFrameworkCore;

namespace LanguageSkillService.Data
{
    public class LanguageSkillDbContext : DbContext
    {
        public LanguageSkillDbContext(DbContextOptions<LanguageSkillDbContext> options) : base(options) { }

        public DbSet<LanguageSkill> LanguageSkills { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<LanguageSkill>().ToTable("YabancıDilPersonels");

            modelBuilder.Entity<LanguageSkill>().HasKey(x => x.Id);
        }
    }
}
