using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace PIzzaConstructor
{
    public class Pizza : PizzaBase, IPriced
    {
        public Guid Id { get; private set; }
        public string Name { get; set; }
        public Base Base { get; set; }
        public Border Border { get; set; }
        public PizzaSize Size { get; set; } = PizzaSize.Маленькая;
        public List<PizzaIngredient> Ingredients { get; set; }

        public decimal Price => CalculatePrice(); 

        public Pizza(string name, Base bas, List<PizzaIngredient> ingredient, Border border = null) : base(name)
        {
            Id = Guid.NewGuid();
            Name = name;
            Base = bas;
            Ingredients = ingredient;
            Border = border;
        }
        public Pizza(Pizza pizzaToCopy) : base(pizzaToCopy.Name)
        {
            Id = Guid.NewGuid();
            Name = pizzaToCopy.Name;
            Base = pizzaToCopy.Base;
            Border = pizzaToCopy.Border;
            Ingredients = pizzaToCopy.Ingredients.Select(i=> new PizzaIngredient {Ingredient = i.Ingredient, Quantity = i.Quantity }).ToList();
            Size = pizzaToCopy.Size;
        }
        public override string ToString()
        {
            string ingredientsList = Ingredients.Count == 0
                ? "Без ингредиентов"
                : string.Join(", ", Ingredients.Select(i => $"{i.Ingredient.Name} x{i.Quantity}"));
            return $"{Name} [{ingredientsList}] - {Price}₽";
        }
        public override decimal CalculatePrice()
        {
            decimal sizeMulti;

            switch (Size)
            {
                case PizzaSize.Маленькая: sizeMulti = 1m; break;
                case PizzaSize.Средняя: sizeMulti = 1.3m; break;
                case PizzaSize.Большая: sizeMulti = 1.6m; break;
                default: sizeMulti = 1m; break;
            }

            return (Base.Price +
                    Ingredients.Sum(i => i.TotalPrice) +
                    (Border?.Price ?? 0)) * sizeMulti;
        }
    }
}

