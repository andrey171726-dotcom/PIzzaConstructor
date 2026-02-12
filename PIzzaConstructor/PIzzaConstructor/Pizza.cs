using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIzzaConstructor
{
    public class Pizza
    {
        public Guid Id { get; private set; }
        public string Name { get; set; }
        public Base Base { get; set; }
        public Border Border { get; set; }
        public PizzaSize Size { get; set; } = PizzaSize.Маленькая;
        public List<PizzaIngredient> Ingredients { get; set; }

        public decimal Price
        {
            get
            {
                decimal SizeMulti;

                switch (Size)
                {
                    case PizzaSize.Маленькая:
                        SizeMulti = 1m;
                        break;

                    case PizzaSize.Средняя:
                        SizeMulti = 1.3m;
                        break;

                    case PizzaSize.Большая:
                        SizeMulti = 1.6m;
                        break;

                    default:
                        SizeMulti = 1m;
                        break;
                }
                return (Base.Price +
                Ingredients.Sum(i => i.TotalPrice) +
                (Border?.Price ?? 0)) * SizeMulti;
            }
            
        }
            

        public Pizza(string name, Base bas, List<PizzaIngredient> ingredient, Border border = null) 
        {
            Id = Guid.NewGuid();
            Name = name;
            Base = bas;
            Ingredients = ingredient;
            Border = border;
        }
        public Pizza(Pizza pizzaToCopy)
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
    }
}

