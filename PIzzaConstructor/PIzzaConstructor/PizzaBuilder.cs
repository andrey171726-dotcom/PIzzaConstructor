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
    
    public partial class PizzaBuilder : Form
    {
        private Pizza BasePizza;
        private Pizza EditedPizza;

        public Pizza PizzaResult { get; private set; }

        public PizzaBuilder(Pizza pizza)
        {
            InitializeComponent();
            EditedPizza = new Pizza(pizza);

            LoadIngredients();
            LoadBases();
            LoadBorders();
            LoadSize();

            RefreshIngredients();
            UpdateTotalPrice();
        }
        private void LoadSize()
        {
            comboSize.DataSource = Enum.GetValues(typeof(PizzaSize));
            comboSize.SelectedItem = EditedPizza.Size;
        }

        private void LoadBases()
        {
            comboBase.DataSource = DataBase.AllBase;
            comboBase.DisplayMember = "Name";
            comboBase.ValueMember = "id";
            comboBase.SelectedItem = EditedPizza.Base;
            basePrice.Text = EditedPizza.Base.Price.ToString();
        }
        private void LoadIngredients()
        {
            comboIngredient.DataSource = DataBase.AllIngredients;
            comboIngredient.DisplayMember = "Name";
            comboIngredient.ValueMember = "id";
        }
        private void LoadBorders()
        {
            var allowedBorders = DataBase.ReadyBorders.Where(b => b.AllowedPizza.Contains(EditedPizza.Name)).ToList();
            comboBorder.DataSource = allowedBorders;
            comboBorder.DisplayMember = "Name";
            comboBorder.ValueMember = "id";

            if(EditedPizza.Border != null && allowedBorders.Contains(EditedPizza.Border))
            {
                comboBorder.SelectedItem = EditedPizza.Border;
            }
            else
            {
                EditedPizza.Border = null;
            }

        }
        private void UpdateTotalPrice()
        {
            if (EditedPizza == null) return;

            decimal ingredientsPrice = 0m;
            foreach (var i in EditedPizza.Ingredients)
            {
                ingredientsPrice += i.TotalPrice;
            }

            decimal borderPrice = EditedPizza.Border != null ? EditedPizza.Border.Price : 0m;
            decimal basePrice = EditedPizza.Base != null ? EditedPizza.Base.Price : 0m;

            decimal sizeMultiplier = 1m;

            switch (EditedPizza.Size)
            {
                case PizzaSize.Маленькая:
                    sizeMultiplier = 1m;
                    break;
                case PizzaSize.Средняя:
                    sizeMultiplier = 1.3m;
                    break;
                case PizzaSize.Большая:
                    sizeMultiplier = 1.6m;
                    break;
                default:
                    sizeMultiplier = 1m;
                    break;
            }

            decimal total = (basePrice + ingredientsPrice + borderPrice) * sizeMultiplier;

            LblTotalPrice.Text = $"Итого: {total}₽";
        }
        private void RefreshIngredients()
        {
            flowLayoutPanel1.Controls.Clear();
            foreach (var ingredient in EditedPizza.Ingredients)
            {
                IngredientsPanel IngredientPanel = new IngredientsPanel(ingredient);
                IngredientPanel.PlusIng += (ing) => { ing.Quantity++; IngredientPanel.UpdateUI(); UpdateTotalPrice(); };
                IngredientPanel.MinusIng += (ing) =>
                {
                    ing.Quantity--;
                    if (ing.Quantity < 0)
                        EditedPizza.Ingredients.Remove(ing);
                    RefreshIngredients();
                    UpdateTotalPrice();
                };
                IngredientPanel.DeleteIng += (ing) =>
                {
                    EditedPizza.Ingredients.Remove(ing); RefreshIngredients(); UpdateTotalPrice();
                };
                flowLayoutPanel1.Controls.Add(IngredientPanel);
            }
        }

        private void PizzaBuilder_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBase.SelectedItem is Base selectedBase)
            {
                EditedPizza.Base = selectedBase;

                basePrice.Text = $"{selectedBase.Price}₽";

                UpdateTotalPrice();
            }

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void AddIngredient_Click(object sender, EventArgs e)
        {
            if (comboIngredient.SelectedItem is Ingredient ingredient)
            {
                int quantity = (int)numericUpDown1.Value;
                var existing = EditedPizza.Ingredients.FirstOrDefault(i => i.Ingredient.Id == ingredient.Id);
                if (existing != null)
                {
                    existing.Quantity ++;
                }
                else
                {
                    EditedPizza.Ingredients.Add(new PizzaIngredient { Ingredient = ingredient, Quantity = quantity });
                }
                RefreshIngredients();
                UpdateTotalPrice();
            }
        }

        private void comboSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(comboBorder.SelectedItem is Border border)
            {
                EditedPizza.Border = border;
            }
            else
            {
                EditedPizza.Border = null;
            }
            UpdateTotalPrice() ;
        }

        private void Confirm_Click(object sender, EventArgs e)
        {
            PizzaResult = EditedPizza;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void comboBorder_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBorder.SelectedItem is Border selectedBorder)
            {
                EditedPizza.Border = selectedBorder;
                BorderPrice.Text = $"{selectedBorder.Price}₽";
                UpdateTotalPrice();
            }
        }

        private void comboSize_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (comboSize.SelectedItem is PizzaSize size)
            {
                EditedPizza.Size = size;
                UpdateTotalPrice();
            }
        }
    }
}
