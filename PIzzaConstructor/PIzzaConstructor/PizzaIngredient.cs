using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIzzaConstructor
{
    public class PizzaIngredient
    {
        public Ingredient Ingredient { get; set; }
        public int Quantity { get; set; }

        public decimal TotalPrice => Ingredient.Price * Quantity;

        public override string ToString()
        {
            return $"{Ingredient.Name} x{Quantity}";
        }
    }
}

