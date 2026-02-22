using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PIzzaConstructor
{
    public static class DataBase
    {
        public static void AddIngredient(Ingredient ingredient)
        {
            AllIngredients.Add(ingredient);
        }
        public static void AddBase(Base base_)
        {
            AllBase.Add(base_);
        }
        public static void AddBorder(Border border)
        {
            ReadyBorders.Add(border);
        }
        public static Ingredient Cheese = new Ingredient("Сыр", 100);
        public static Ingredient Tomato = new Ingredient("Томаты", 50);
        public static Ingredient Pepperoni = new Ingredient("Пепперони", 150);
        public static Ingredient Ham = new Ingredient("Ветчина", 130);
        public static Ingredient Mushrooms = new Ingredient("Грибы", 80);
        public static Ingredient Chicken = new Ingredient("Курица", 120);
        public static Ingredient Pineapple = new Ingredient("Ананас", 90);
        public static Ingredient Bacon = new Ingredient("Бекон", 140);
        public static Ingredient Onion = new Ingredient("Лук", 40);
        public static Ingredient Olives = new Ingredient("Оливки", 70);
        public static Ingredient Corn = new Ingredient("Кукуруза", 60);
        public static Ingredient BBQSauce = new Ingredient("Соус Барбекю", 50);

        public static List<Ingredient> AllIngredients = new List<Ingredient>
        {
        Cheese, Tomato, Pepperoni, Ham, Mushrooms, Chicken,
        Pineapple, Bacon, Onion, Olives, Corn, BBQSauce
        };

        public static Base Classic = new Base("Классическая", 200);
        public static Base Thin = new Base("Тонкая", 220);
        public static Base Thick = new Base("Толстая", 230);

        public static List<Base> AllBase = new List<Base>
        {
            Classic, Thin, Thick
        };

        public static Border NoBorder = new Border(
       "Без бортика",
       0,
       new List<string> { "Пепперони", "Маргарита", "4 сыра", "Гавайская", "Барбекю", "Грибная", "Своя пицца"});

        public static Border CheeseBorder = new Border(
       "Сырный бортик",
       120,
       new List<string> { "Пепперони", "Маргарита", "4 сыра", "Своя пицца" });

        public static Border SesameBorder = new Border(
            "Кунжутный бортик",
            80,
            new List<string> { "Гавайская", "Барбекю", "Грибная", "Своя пицца" });

        public static List<Border> ReadyBorders = new List<Border>
        {
            NoBorder, CheeseBorder, SesameBorder
        };

        public static List<Pizza> ReadyPizza = new List<Pizza>
        {
         new Pizza("Маргарита", Classic, new List<PizzaIngredient>
        {
            new PizzaIngredient { Ingredient = Tomato, Quantity = 1 },
            new PizzaIngredient { Ingredient = Cheese, Quantity = 1 }
        }),

        new Pizza("Пепперони", Classic, new List<PizzaIngredient>
        {
            new PizzaIngredient { Ingredient = Tomato, Quantity = 1 },
            new PizzaIngredient { Ingredient = Cheese, Quantity = 1 },
            new PizzaIngredient { Ingredient = Pepperoni, Quantity = 1 }
        }), 

        new Pizza("4 сыра", Classic, new List<PizzaIngredient>
        {
            new PizzaIngredient { Ingredient = Cheese, Quantity = 4 }
        }),

        new Pizza("Барбекю", Classic, new List<PizzaIngredient>
        {
            new PizzaIngredient { Ingredient = Chicken, Quantity = 1 },
            new PizzaIngredient { Ingredient = Bacon, Quantity = 1 },
            new PizzaIngredient { Ingredient = BBQSauce, Quantity = 1 },
            new PizzaIngredient { Ingredient = Onion, Quantity = 1 }
        }),

        new Pizza("Гавайская", Classic, new List<PizzaIngredient>
        {
            new PizzaIngredient { Ingredient = Chicken, Quantity = 1 },
            new PizzaIngredient { Ingredient = Pineapple, Quantity = 1 },
            new PizzaIngredient { Ingredient = Cheese, Quantity = 1 }
        }),

        new Pizza("Грибная", Classic, new List<PizzaIngredient>
        {
            new PizzaIngredient { Ingredient = Mushrooms, Quantity = 1 },
            new PizzaIngredient { Ingredient = Cheese, Quantity = 1 },
            new PizzaIngredient { Ingredient = Onion, Quantity = 1 }
        }),
        new Pizza ("Своя пицца",Classic, new List<PizzaIngredient>
        {

        })
        };
        public static List<Order> Orders = new List<Order>();
    }
}
