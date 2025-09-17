using Ecommerce.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Services
{
    internal class StoreService
    {
        private readonly List<Product> _products = new()
    {
        new Product(1, "Laptop", 1200m),
        new Product(2, "Headphones", 150m),
        new Product(3, "Mouse", 40m),
        new Product(4, "Keyboard", 70m)
    };

        public void ShowProducts()
        {
            Console.WriteLine("\n Available Products:");
            foreach (var p in _products)
            {
                Console.WriteLine(p);
            }
        }

        public Product? GetProductById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }
    }
}
