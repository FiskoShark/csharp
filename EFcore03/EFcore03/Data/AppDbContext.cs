using System;
using System.Collections.Generic;
using System.Text;


using EFcore03.Models;
using Microsoft.EntityFrameworkCore;

namespace EFcore03.Data;

public class AppDbContext : DbContext
{
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // --- Перейменування таблиці Product
        modelBuilder.Entity<Product>()
            .ToTable("ProductsTable");

        // --- Precision для Price
        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasPrecision(10, 2);

        // --- Обовязкове поле TotalAmount
        modelBuilder.Entity<Order>()
            .Property(o => o.TotalAmount)
            .IsRequired();

        // --- Унікальний індекс Category.Title
        modelBuilder.Entity<Category>()
            .HasIndex(c => c.Title)
            .IsUnique();

        // --- Індекс Product.Name
        modelBuilder.Entity<Product>()
            .HasIndex(p => p.Name);

        //
        // Автоматична дата створення продукту
        modelBuilder.Entity<Product>()
            .Property(p => p.CreatedAt)
            .HasDefaultValueSql("GETDATE()");

        // Автоматична дата створення замовлення
        modelBuilder.Entity<Order>()
            .Property(o => o.OrderDate)
            .HasDefaultValueSql("GETDATE()");


        // Автоматична генерація Id
        modelBuilder.Entity<Category>()
            .Property(c => c.Id)
            .ValueGeneratedOnAdd();

        modelBuilder.Entity<Product>()
            .Property(p => p.Id)
            .ValueGeneratedOnAdd();

        modelBuilder.Entity<Order>()
            .Property(o => o.Id)
            .ValueGeneratedOnAdd();
    }


}


