using System;
using System.Collections.Generic;
using System.Text;
using EFCoreFirstTask.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreFirstTask.Data
{
    internal class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Teacher> Teachers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\mssqllocaldb;Database=EFCoreFirstTaskDb;Trusted_Connection=True;MultipleActiveResultSets=true");
        }
    }
}
