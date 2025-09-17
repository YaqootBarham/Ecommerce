using Ecommerce.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Services
{
    internal class CustomerService
    {
        private readonly List<Customer> _customers = new();
        private int _nextId = 1;

        public Customer? SignIn(string name, string password)
        {
            return _customers.FirstOrDefault(c => c.Name == name && c.Password == password);
        }

        public Customer SignUp(string name, string password)
        {
            var customer = new Customer(_nextId++, name, password);
            _customers.Add(customer);
            return customer;
        }
    }
}
