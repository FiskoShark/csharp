using EFcore02.Data;
using EFcore02.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFcore02.Services
{
    internal class StoreService
    {
        private readonly StoreDbContext _context;
        private readonly LogDbContext _logContext;

        public StoreService(StoreDbContext context, LogDbContext logContext)
        { _context = context; _logContext = logContext; }

        public void AddProduct(Product product)
        {
            product.CreatedAt = DateTime.Now;

            _context.Products.Add(product);
            _context.SaveChanges();


            var log = new ActionLog
            {
                ActionType = "ADD",
                Description = $"Added product: {product.Name}",
                CreatedAt = DateTime.Now
            };

            _logContext.ActionLogs.Add(log);
            _logContext.SaveChanges();
        }
    }
}
