
using EFcore02.Data;
using Microsoft.EntityFrameworkCore;

namespace EFcore02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string storeConnection =
                @"Server=(localdb)\MSSQLLocalDB;Database=StoreDb;Trusted_Connection=True;TrustServerCertificate=True;";

            string logConnection =
                "Server=localhost;Port=3306;Database=LogsDb;User=root;Password=Password123;";

            string statisticsConnection =
                "Host=localhost;Port=5432;Database=StatisticsDb;Username=postgres;Password=Password123;";



            var storeOptions = new DbContextOptionsBuilder<StoreDbContext>()
                .UseSqlServer(storeConnection)
                .Options;

            var logOptions = new DbContextOptionsBuilder<LogDbContext>()
                .UseMySQL(logConnection)
                .Options;

            var statisticsOptions = new DbContextOptionsBuilder<StatisticsDbContext>()
                .UseNpgsql(statisticsConnection)
                .Options;




            using (var storeDb = new StoreDbContext(storeOptions))
            {
                bool created = storeDb.Database.EnsureCreated();
                Console.WriteLine($"SQL Server: {(created ? "БД створена" : "БД вже існує")}");
            }

            using (var logDb = new LogDbContext(logOptions))
            {
                bool created = logDb.Database.EnsureCreated();
                Console.WriteLine($"MySQL: {(created ? "БД створена" : "БД вже існує")}");
            }

            using (var statisticsDb = new StatisticsDbContext(statisticsOptions))
            {
                bool created = statisticsDb.Database.EnsureCreated();
                Console.WriteLine($"PostgreSQL: {(created ? "БД створена" : "БД вже існує")}");
            }

        }
    }
}


//