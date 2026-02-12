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
    public partial class IngredientsPanel : UserControl
    {
        public PizzaIngredient PizzaIngredient { get; private set; }
        public event Action<PizzaIngredient> PlusIng;
        public event Action<PizzaIngredient> MinusIng;
        public event Action<PizzaIngredient> DeleteIng;
        public IngredientsPanel(PizzaIngredient pizzaIngredient)
        {
            InitializeComponent();
            PizzaIngredient = pizzaIngredient;
            UpdateUI();
        }
        public void UpdateUI()
        {
            IngredientName.Text = $"{PizzaIngredient.Ingredient.Name} x{PizzaIngredient.Quantity} - {PizzaIngredient.TotalPrice}₽";
        }



        private void PlusIngredient_Click(object sender, EventArgs e)
        {
            PlusIng?.Invoke(PizzaIngredient);
        }

        private void MinusIngredient_Click(object sender, EventArgs e)
        {
            MinusIng?.Invoke(PizzaIngredient);
        }

        private void DeleteIngredient_Click(object sender, EventArgs e)
        {
            DeleteIng?.Invoke(PizzaIngredient);
        }
    }
}
