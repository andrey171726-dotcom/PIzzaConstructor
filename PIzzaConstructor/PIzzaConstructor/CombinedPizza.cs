using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIzzaConstructor
{
    internal class CombinedPizza : PizzaBase
    {
        public Pizza LeftHalf { get; set; }
        public Pizza RightHalf { get; set; }

        public CombinedPizza(Pizza left, Pizza right) : base($"Комбинированная: {left.Name} + {right.Name}")
        {
            LeftHalf = left;
            RightHalf = right;
        }

        public override decimal CalculatePrice()
        {
            return (LeftHalf.CalculatePrice() + RightHalf.CalculatePrice()) / 2;
        }
    }
}
