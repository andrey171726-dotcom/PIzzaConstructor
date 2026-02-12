using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIzzaConstructor
{
    public class Ingredient
    {
        public Guid Id { get; private set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        
        public Ingredient(string name, decimal price)
        {
            Id = Guid.NewGuid();
            Name = name;
            Price = price;  
        }
    }
}
