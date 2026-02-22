using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIzzaConstructor
{
    public abstract class PizzaBase: IPriced
    {
        public Guid id {  get; private set;}
        public string Name { get; set;}
        public abstract decimal CalculatePrice();
        public override string ToString()
        {
            return $"{Name} — {CalculatePrice()}₽";
        }
        protected PizzaBase(string name)
        {
            Name = name;
        }
    }
}
