using System;
using System.Collections.Generic;
using System.Text;

using EFcore04.Models;
using Microsoft.EntityFrameworkCore;

namespace EFcore04.Data;

public class AppDbContext : DbContext
{
    public DbSet<Library> Libraries { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<ArchivedBook> ArchivedBooks { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    { 
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Library>()
            .HasMany(l => l.Books)
            .WithOne(b => b.Library)
            .HasForeignKey(b => b.LibraryId)
            .OnDelete(DeleteBehavior.Cascade);


        modelBuilder.Entity<Book>()
            .Property(b => b.IsAvailable)
            .HasDefaultValue(true);


    }
}


