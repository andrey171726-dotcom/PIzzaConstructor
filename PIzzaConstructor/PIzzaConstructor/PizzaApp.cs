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
        private List<OrderItem> BasketItems = new List<OrderItem>();

        private decimal TotalPrice = 0;
        public void AddPizzaBasket(Pizza pizza)
        {
            var item = new OrderItem
            {
                Pizza = pizza
            };

            BasketItems.Add(item);
            basket.Items.Add(item);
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
            TotalPrice = BasketItems.Sum(i => i.Price);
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
            if (!BasketItems.Any())
            {
                MessageBox.Show("Корзина пуста!");
                return;
            }

            Order order = new Order
            {
                Items = BasketItems.ToList()
            };

            DataBase.Orders.Add(order);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Заказ №{order.Id}");
            sb.AppendLine($"Время: {order.CreatedAt}");
            sb.AppendLine("----------------");

            foreach (var item in order.Items)
                sb.AppendLine(item.ToString());

            sb.AppendLine("----------------");
            sb.AppendLine($"Итого: {order.TotalPrice}₽");

            MessageBox.Show(sb.ToString());

            BasketItems.Clear();
            basket.Items.Clear();
            UpdateSum();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (basket.SelectedItem != null && basket.SelectedItem is OrderItem selectedPizza)
            {
                basket.Items.Remove(basket.SelectedItem);
                BasketItems.Remove(selectedPizza);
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
            BasketItems.Clear();
            UpdateSum();
            sum.Text = "";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (!DataBase.Orders.Any())
            {
                MessageBox.Show("Заказов пока нет");
                return;
            }

            StringBuilder sb = new StringBuilder();

            foreach (var order in DataBase.Orders)
            {
                sb.AppendLine($"Заказ: {order.Id}");
                sb.AppendLine($"Время создания: {order.CreatedAt}");

                if (order.ScheduledTime.HasValue)
                    sb.AppendLine($"Отложен до: {order.ScheduledTime.Value}");

                sb.AppendLine("Пиццы:");

                foreach (var item in order.Items)
                {
                    if (item.Pizza is Pizza classic)
                    {
                        string ingredients = classic.Ingredients.Count == 0
                            ? "Без ингредиентов"
                            : string.Join(", ", classic.Ingredients.Select(i => $"{i.Ingredient.Name} x{i.Quantity}"));

                        sb.AppendLine($"  • {classic.Name} [{ingredients}] — {item.Price}₽");
                    }
                    else if (item.Pizza is CombinedPizza combo)
                    {
                        sb.AppendLine($"  • {combo.Name} (Комбинированная):");
                        sb.AppendLine($"      - Левая половина: {combo.LeftHalf.Name} — {combo.LeftHalf.CalculatePrice()}₽");
                        sb.AppendLine($"      - Правая половина: {combo.RightHalf.Name} — {combo.RightHalf.CalculatePrice()}₽");
                        sb.AppendLine($"      Итого: {item.Price}₽");
                    }
                }

                sb.AppendLine($"Сумма заказа: {order.TotalPrice}₽");
                sb.AppendLine(new string('-', 40));
            }

            MessageBox.Show(sb.ToString(), "Все заказы");
        }
    }
}
