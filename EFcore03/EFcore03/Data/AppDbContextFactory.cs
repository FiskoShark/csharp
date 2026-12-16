using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EFcore03.Data;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=EFcore03Db;Trusted_Connection=True;TrustServerCertificate=True;"
            )
            .Options;

        return new AppDbContext(options);
    }
}

