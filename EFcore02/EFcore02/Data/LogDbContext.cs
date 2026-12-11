using EFcore02.Models;
using Microsoft.EntityFrameworkCore;

namespace EFcore02.Data
{
    public class LogDbContext : DbContext
    {
        public LogDbContext(DbContextOptions<LogDbContext> options)
            : base(options)
        {
        }

        public DbSet<ActionLog> ActionLogs { get; set; }
    }
}