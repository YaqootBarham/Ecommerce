using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Models
{
    internal class Customer
    {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Password { get; set; }

            public Customer(int id, string name, string password)
            {
                Id = id;
                Name = name;
                Password = password;
            }

            public override string ToString() => $"{Id}: {Name}";
        }
}
