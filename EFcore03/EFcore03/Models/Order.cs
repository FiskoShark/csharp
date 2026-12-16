using System;
using System.Collections.Generic;
using System.Text;

namespace EFcore03.Models;

public class Order
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    public decimal TotalAmount { get; set; }

    public DateTime OrderDate { get; set; }
}


