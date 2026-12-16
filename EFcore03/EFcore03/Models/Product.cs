using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EFcore03.Models;

public class Product
{
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    public int CategoryId { get; set; }

    public Category Category { get; set; } = null!;

    [Precision(10, 2)]
    public decimal Price { get; set; }

    public DateTime CreatedAt { get; set; }

    public List<Order> Orders { get; set; } = new();
}