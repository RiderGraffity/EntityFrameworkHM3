using System;
using System.Collections.Generic;

namespace EntityFrameworkHM1
{
    public class Category
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public List<Product> Products { get; set; } = new List<Product>();
    }

    public class Product
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public decimal Price { get; set; }
        public bool IsDeleted { get; set; } = false; 
        public Guid CategoryId { get; set; }
        public Category Category { get; set; }
    }
}