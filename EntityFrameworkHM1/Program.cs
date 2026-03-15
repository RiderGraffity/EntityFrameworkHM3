using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EntityFrameworkHM1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var db = new CategoryesContext();
            db.Database.EnsureDeleted(); 
            db.Database.EnsureCreated();

            SeedData(db); 

            var categories = db.Categories.Include(c => c.Products).ToList();



            foreach (var cat in categories)
            {
                Console.WriteLine($" Categoty: {cat.Name}");


                var deletedItems = cat.Products.Where(p => p.IsDeleted).Select(p => p.Name).ToList();
                Console.WriteLine($"Delited: {(deletedItems.Any() ? string.Join(", ", deletedItems) : "absend")}");


                var activeProducts = cat.Products.Where(p => !p.IsDeleted).ToList();
                Console.WriteLine($"Count of goods: {activeProducts.Count}");

                if (activeProducts.Any())
                {

                    var cheapest = activeProducts.OrderBy(p => p.Price).First();
                    Console.WriteLine($"Lowest price: {cheapest.Name} ({cheapest.Price}  grn)");

                    var avgPrice = activeProducts.Average(p => p.Price);
                    Console.WriteLine($"averege price: {avgPrice:F2} grn");
                }
            }

            Console.ReadKey();
        }


        static void SeedData(CategoryesContext db)
        {
            var cat1 = new Category { Name = "Electronika" };
            cat1.Products.AddRange(new List<Product> {
                new Product { Name = "Smartfon", Price = 15000 },
                new Product { Name = "Notepad", Price = 35000 },
                new Product { Name = "Old player", Price = 200, IsDeleted = true } 
            });

            var cat2 = new Category { Name = "Home goods" };
            cat2.Products.AddRange(new List<Product> {
                new Product { Name = "catle", Price = 800 },
                new Product { Name = "Microvaver", Price = 3200 },
                new Product { Name = "destroyed fen", Price = 150, IsDeleted = true } 
            });

            db.Categories.AddRange(cat1, cat2);
            db.SaveChanges();
        }
    }
}