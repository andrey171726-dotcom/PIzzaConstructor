using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Label = System.Windows.Forms.Label;


namespace PIzzaConstructor
{
    public partial class PizzaControl : UserControl
    {
        private List<Panel> pizzaPanels;
        private List<Label> pizzaLabels;

        public PizzaControl()
        {
            InitializeComponent();
            this.Load += PizzaCntrLoad;
        }

        private void PizzaCntrLoad(object sender, EventArgs e)
        {
            //pizzaPanels = new List<Panel>
            //{
            //    panel1,
            //    panel2,
            //    panel3,
            //    panel4,
            //    panel5,
            //    panel6
            //};

            //pizzaLabels = new List<Label>
            //{
            //    Pizza2name,
            //    Pizza1name,
            //    Pizza4name,
            //    Pizza3name,
            //    Pizza5name,
            //    Pizza6name
            //};
            FillPizzaCards();
        }

        private void FillPizzaCards() 
        {
            var Pizza = DataBase.ReadyPizza;
            flowLayoutPanel1.Controls.Clear();
            //for (int i = 0; i < pizzaPanels.Count && i < Pizza.Count;i++)
            //{
            //    var pizza = Pizza[i];
            //    pizzaPanels[i].Tag = pizza;
            //    pizzaLabels[i].Text = $"{pizza.Name}\n Основа:{pizza.Base.Name}\n" +
            //        $"Цена:{pizza.Price}₽";
            //}
            foreach (var pizza in Pizza)
            {
                PizzaCard PizzaCard = new PizzaCard(pizza);
                flowLayoutPanel1.Controls.Add(PizzaCard);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void PepDob_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            Panel panel = btn.Parent as Panel;

            if(panel?.Tag is Pizza pizza) 
            {
                ((PizzaApp)ParentForm).AddPizzaBasket(pizza);
            }
        }

        private void PepUb_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            Panel panel = btn.Parent as Panel;

            if(panel?.Tag is Pizza pizza)
            {
                ((PizzaApp)ParentForm).DeletePizzaBasket(pizza);
            }
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Pizza1name_Click(object sender, EventArgs e)
        {
            
        }

        private void MarDob_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            Panel panel = btn.Parent as Panel;

            if (panel?.Tag is Pizza pizza)
            {
                ((PizzaApp)ParentForm).AddPizzaBasket(pizza);
            }
        }

        private void FourchDob_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            Panel panel = btn.Parent as Panel;

            if (panel?.Tag is Pizza pizza)
            {
                ((PizzaApp)ParentForm).AddPizzaBasket(pizza);
            }
        }

        private void BarDob_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            Panel panel = btn.Parent as Panel;

            if (panel?.Tag is Pizza pizza)
            {
                ((PizzaApp)ParentForm).AddPizzaBasket(pizza);
            }
        }

        private void GavDob_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            Panel panel = btn.Parent as Panel;

            if (panel?.Tag is Pizza pizza)
            {
                ((PizzaApp)ParentForm).AddPizzaBasket(pizza);
            }
        }

        private void GpDob_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            Panel panel = btn.Parent as Panel;

            if (panel?.Tag is Pizza pizza)
            {
                ((PizzaApp)ParentForm).AddPizzaBasket(pizza);
            }
        }

        private void MarUb_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            Panel panel = btn.Parent as Panel;

            if (panel?.Tag is Pizza pizza)
            {
                ((PizzaApp)ParentForm).DeletePizzaBasket(pizza);
            }
        }

        private void FourchUB_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            Panel panel = btn.Parent as Panel;

            if (panel?.Tag is Pizza pizza)
            {
                ((PizzaApp)ParentForm).DeletePizzaBasket(pizza);
            }
        }

        private void BarUb_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            Panel panel = btn.Parent as Panel;

            if (panel?.Tag is Pizza pizza)
            {
                ((PizzaApp)ParentForm).DeletePizzaBasket(pizza);
            }
        }

        private void GavUb_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            Panel panel = btn.Parent as Panel;

            if (panel?.Tag is Pizza pizza)
            {
                ((PizzaApp)ParentForm).DeletePizzaBasket(pizza);
            }
        }

        private void GpUb_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            Panel panel = btn.Parent as Panel;

            if (panel?.Tag is Pizza pizza)
            {
                ((PizzaApp)ParentForm).DeletePizzaBasket(pizza);
            }
        }
    }
}
