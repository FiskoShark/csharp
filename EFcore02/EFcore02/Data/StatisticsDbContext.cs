using EFcore02.Models;
using Microsoft.EntityFrameworkCore;

namespace EFcore02.Data
{
    public class StatisticsDbContext : DbContext
    {
        public StatisticsDbContext(DbContextOptions<StatisticsDbContext> options)
            : base(options)
        {
        }

        public DbSet<SystemStatistics> Statistics { get; set; }
    }
}
