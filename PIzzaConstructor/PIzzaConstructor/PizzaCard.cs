using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PIzzaConstructor
{
    public partial class PizzaCard : UserControl
    {
        public Pizza Pizza { get; set; }
        public event Action<Pizza> AddToBasket;

        public PizzaCard(Pizza pizza)
        {
            InitializeComponent();
            Pizza = pizza;
            UpdateUI();
        }

        private void UpdateUI()
        {
            string ingredientsText = Pizza.Ingredients.Count == 0
           ? "Без ингредиентов"
           : string.Join(", ", Pizza.Ingredients.Select(i => $"{i.Ingredient.Name} x{i.Quantity}"));

            label1.Text =
            $"{Pizza.Name}\n" +
            $"Состав: {ingredientsText}\n" +
            $"Цена: {Pizza.Price}₽";
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Pizza pizzaCopy = new Pizza(Pizza);
            PizzaBuilder builder = new PizzaBuilder(pizzaCopy);
            if (builder.ShowDialog() == DialogResult.OK)
            {
                Pizza editedPizza = builder.PizzaResult;
                AddToBasket?.Invoke(editedPizza);
            }
        }
    }
}
