using LogsService.Entities;
using Microsoft.EntityFrameworkCore;

namespace LogsService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options) { }

        public DbSet<LoginLog> LoginLogs { get; set; }
    }
}

