using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIzzaConstructor
{
    public class Base
    {
        public Guid Id { get; private set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        public Base(string name, decimal price, Base classic = null)
        {
            if (classic != null && price > classic.Price * 1.2m)
                throw new Exception("Цена основы превышает допустимую");
            Id = Guid.NewGuid();
            Name = name;
            Price = price;
        }
    }
}
