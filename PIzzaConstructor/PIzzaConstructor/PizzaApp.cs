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
    public partial class PizzaApp : Form
    {
        private int numberOrder = 0;
        private List<Pizza> BasketPizzas = new List<Pizza> { };

        private decimal TotalPrice = 0;
        public void AddPizzaBasket(Pizza pizza)
        {
            BasketPizzas.Add(pizza);
            basket.Items.Add(pizza);
            UpdateSum();
        }
        private void LoadPizzaCard()
        {
            flowLayoutPanel1.Controls.Clear();
            foreach (var pizza in DataBase.ReadyPizza)
            {
                PizzaCard card = new PizzaCard(pizza);
                card.AddToBasket += AddPizzaBasket;
                flowLayoutPanel1.Controls.Add(card);
            }
        }

        private void UpdateSum()
        {
            TotalPrice = BasketPizzas.Sum(p => p.Price);
            sum.Text = $"Сумма: {TotalPrice}₽";
        }

        public void DeletePizzaBasket(Pizza pizza)
        {
            basket.Items.Remove($"{pizza.Name} - {pizza.Price}₽");

            TotalPrice -= pizza.Price;

            sum.Text = $"Сумма заказа: {TotalPrice}₽";
        }
        //private void BtnOpenPizzaBuilder(Pizza selectedPizza)
        //{
        //    PizzaBuilder builder = new PizzaBuilder(selectedPizza);

        //    if (builder.ShowDialog() == DialogResult.OK)
        //    {
        //        Pizza pizzaToAdd = builder.PizzaResult;
        //        BasketPizzas.Add(pizzaToAdd);
        //        basket.Items.Add(pizzaToAdd);
        //        UpdateSum();
        //    }
        //}
        public PizzaApp()
        {
            InitializeComponent();
            LoadPizzaCard();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pizza_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();

            PizzaControl pizzaControl = new PizzaControl();

            pizzaControl.Dock = DockStyle.Fill;

            flowLayoutPanel1.Controls.Add(pizzaControl);
        }

        private void basket_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void sum_Click(object sender, EventArgs e)
        {

        }

        private void order_Click(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            if (BasketPizzas.Count == 0)
            {
                MessageBox.Show("Корзина пуста!");
                return;
            }
            numberOrder++;
            string TimeOrder = DateTime.Now.ToString("HH:mm:ss");
            sb.AppendLine($"Ваш заказ №{numberOrder}");
            sb.AppendLine($"Время заказ:{TimeOrder}");
            sb.AppendLine("-----------------------------");
            foreach (var pizza in BasketPizzas)
            {
                string ingredientsText = pizza.Ingredients.Count == 0
                ? "Без ингредиентов"
                : string.Join(", ", pizza.Ingredients.Select(i => $"{i.Ingredient.Name} x{i.Quantity}"));
                sb.AppendLine($"{pizza.Name}:{ingredientsText} - {pizza.Price}₽");
            }
            sb.AppendLine("-----------------------------");
            sb.AppendLine($"Итого: {BasketPizzas.Sum(p => p.Price)}₽");
            sb.AppendLine();
            sb.AppendLine("Пицца готовится 🍕");
            MessageBox.Show(sb.ToString(), "Оформление заказа");

            BasketPizzas.Clear();
            basket.Items.Clear();
            UpdateSum();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (basket.SelectedItem != null && basket.SelectedItem is Pizza selectedPizza)
            {
                basket.Items.Remove(basket.SelectedItem);
                BasketPizzas.Remove(selectedPizza);
                UpdateSum();
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите элемент для удаления.");
            }
        }

        private void MainMenu_Click(object sender, EventArgs e)
        {
            LoadPizzaCard();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();
            var control = new AddIngredient();
            flowLayoutPanel1.Controls.Add(control);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            basket.Items.Clear();
            BasketPizzas.Clear();
            UpdateSum();
            sum.Text = "";
        }
    }
}
