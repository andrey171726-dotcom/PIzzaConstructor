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
    public partial class AddIngredient : UserControl
    {
        public AddIngredient()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
         
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string NewIngredientName = NameNewIngredient.Text;
            decimal NewIngredientPrice = PriceNewIngredient.Value;
            if(NewIngredientName  == "")
            {
                MessageBox.Show("Введите название Ингредиента");
                return;
            }
            Ingredient newingredient = new Ingredient(NewIngredientName,NewIngredientPrice);
            DataBase.AddIngredient(newingredient);
            MessageBox.Show("Ингредиент успешно добавлен!");
            NameNewIngredient.Clear();
            PriceNewIngredient.Value = 0;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string NewBorderName = NameNewBorder.Text;
            decimal NewBorderPrice = PriceNewBorder.Value;
            List<string> NewBorderallowedPizzas = new List<string>();
            foreach(var pizza in AllowedPizzaNewBorder.SelectedItems)
            {
                NewBorderallowedPizzas.Add(pizza.ToString());
            }
            if (NewBorderName == "")
            {
                MessageBox.Show("Введите название бортика");
                return;
            }
            NewBorderallowedPizzas.Add("Своя пицца");
            Border newBorder = new Border(NewBorderName, NewBorderPrice, NewBorderallowedPizzas);
            DataBase.AddBorder(newBorder);
            MessageBox.Show("Бортик успешно добавлен!");
            NameNewBorder.Clear();
            PriceNewBorder.Value = 0;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string NewBaseName = NameNewBase.Text;
            decimal NewBasePrice = PriceNewBase.Value;
            if (NewBaseName == "")
            {
                MessageBox.Show("Введите название Основы");
                return;
            }
            Base newBase = new Base(NewBaseName, NewBasePrice);
            DataBase.AddBase(newBase);
            MessageBox.Show("Основа успешно добавлен!");
            NameNewBase.Clear();
            PriceNewBase.Value = 0;
        }
    }
}
