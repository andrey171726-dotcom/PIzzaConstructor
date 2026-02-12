using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIzzaConstructor
{
    public class Border
    {
        public Guid Id { get; private set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        public List<string> AllowedPizza { get; set; }

        public Border(string name , decimal price, List<string> allowedPizza) 
        {
            Id = Guid.NewGuid();
            Name = name;
            Price = price;
            AllowedPizza = allowedPizza;
        }
    }
}
