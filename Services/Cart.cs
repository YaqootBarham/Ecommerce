using Ecommerce.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Services
{
    internal class Cart
    {
        private readonly List<Product> _items = new();

        public void AddProduct(Product product)
        {
            _items.Add(product);
            Console.WriteLine($"{product.Name} added to cart!");
        }

        public void ShowCart()
        {
            if (_items.Count == 0)
            {
                Console.WriteLine("Your cart is empty.");
                return;
            }

            Console.WriteLine("\n Your Cart:");
            foreach (var item in _items)
                Console.WriteLine(item);

            Console.WriteLine($"Total: {GetTotal():C}");
        }

        public decimal GetTotal() => _items.Sum(p => p.Price);

        public void Checkout(decimal discount = 0)
        {
            ShowCart();
            if (_items.Count == 0) return;

            var total = GetTotal();
            if (discount > 0)
            {
                var discountAmount = total * discount;
                total -= discountAmount;
                Console.WriteLine($" Discount applied: -{discountAmount:C}");
            }

            Console.WriteLine($" Final Total: {total:C}");
            Console.WriteLine("Thank you for shopping!");
            _items.Clear();
        }
    }
}
