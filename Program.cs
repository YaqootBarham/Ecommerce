using Ecommerce.Models;
using Ecommerce.Services;
internal class Program
    {
        static void Main(string[] args)
        {
            var store = new StoreService();
            var cart = new Cart();
            var customerService = new CustomerService();
            Customer? currentCustomer = null;

            Console.WriteLine("===== Welcome to E-Commerce Console App =====");

            while (currentCustomer == null)
            {
                Console.WriteLine("\n1. Sign In");
                Console.WriteLine("2. Sign Up");
                Console.Write("Choose an option: ");
                var choice = Console.ReadLine();

                Console.Write("Enter username: ");
                var name = Console.ReadLine() ?? "";
                Console.Write("Enter password: ");
                var pass = Console.ReadLine() ?? "";

                if (choice == "1")
                {
                    currentCustomer = customerService.SignIn(name, pass);
                    if (currentCustomer == null)
                        Console.WriteLine(" Invalid credentials. Try again.");
                    else
                        Console.WriteLine($" Welcome back, {currentCustomer.Name}!");
                }
                else if (choice == "2")
                {
                    currentCustomer = customerService.SignUp(name, pass);
                    Console.WriteLine($"Account created! Welcome, {currentCustomer.Name}!");
                }
                else
                {
                    Console.WriteLine(" Invalid option.");
                }
            }

            while (true)
            {
                Console.WriteLine("\n===== Main Menu =====");
                Console.WriteLine("1. View Products");
                Console.WriteLine("2. Add to Cart");
                Console.WriteLine("3. View Cart");
                Console.WriteLine("4. Checkout");
                Console.WriteLine("0. Exit");
                Console.Write("Choose an option: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        store.ShowProducts();
                        break;

                    case "2":
                        store.ShowProducts();
                        Console.Write("Enter Product ID to add: ");
                        if (int.TryParse(Console.ReadLine(), out int id))
                        {
                            var product = store.GetProductById(id);
                            if (product != null)
                                cart.AddProduct(product);
                            else
                                Console.WriteLine(" Invalid Product ID.");
                        }
                        else
                        {
                            Console.WriteLine(" Please enter a valid number.");
                        }
                        break;

                    case "3":
                        cart.ShowCart();
                        break;

                    case "4":
                        Console.Write("Do you have a discount code? (yes/no): ");
                        var hasDiscount = Console.ReadLine()?.ToLower();
                        decimal discount = 0;
                        if (hasDiscount == "yes")
                        {
                            Console.Write("Enter discount code: ");
                            var code = Console.ReadLine();
                            if (code == "SAVE10")
                            {
                                discount = 0.1m;
                                Console.WriteLine(" 10% discount applied!");
                            }
                            else
                            {
                                Console.WriteLine(" Invalid code.");
                            }
                        }
                        cart.Checkout(discount);
                        break;

                    case "0":
                        Console.WriteLine("Goodbye!");
                        return;

                    default:
                        Console.WriteLine(" Invalid choice, try again.");
                        break;
                }
            }
        }
    }

