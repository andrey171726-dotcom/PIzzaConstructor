using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIzzaConstructor
{
    public class OrderItem
    {
        public Guid Id { get; private set; } = Guid.NewGuid();

        public PizzaBase Pizza { get; set; }

        public decimal Price
        {
            get
            {
                decimal price = Pizza.CalculatePrice();
                return price;
            }
        }

        public override string ToString()
        {
            return $"{Pizza.Name} — {Price}₽";
        }
    }
}
