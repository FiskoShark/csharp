
using EFcore03.Data;
using EFcore03.Models;
using Microsoft.EntityFrameworkCore;

var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseSqlServer(
        @"Server=(localdb)\MSSQLLocalDB;Database=EFcore03Db;Trusted_Connection=True;TrustServerCertificate=True;"
    )
    .Options;

using var db = new AppDbContext(options);

try
{
    var category = new Category
    { Title = "Test Category" };

    var product = new Product
    {
        Name = "Test Product",
        Price = 19.99m,
        Category = category
    };

    var order = new Order
    {
        Product = product,
        TotalAmount = 19.99m
    };

    db.Orders.Add(order);
    db.SaveChanges();

    Console.WriteLine($"Category ID: {category.Id}");
    Console.WriteLine($"Product ID: {product.Id}");
    Console.WriteLine($"Order ID: {order.Id}");

    Console.WriteLine($"Product created: {product.CreatedAt}");
    Console.WriteLine($"Order created: {order.OrderDate}");





    db.Orders.Remove(order);
    db.Products.Remove(product);
    db.Categories.Remove(category);

    db.SaveChanges();

    Console.WriteLine("Test data removed.");
}
catch (Exception ex)
{
    Console.WriteLine("ERROR: " + ex.Message);
    Console.WriteLine("INNER ERROR: " + ex.InnerException?.Message);
}

