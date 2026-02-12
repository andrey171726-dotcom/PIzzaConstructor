namespace PIzzaConstructor
{
    partial class IngredientsPanel
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.IngredientName = new System.Windows.Forms.Label();
            this.PlusIngredient = new System.Windows.Forms.Button();
            this.MinusIngredient = new System.Windows.Forms.Button();
            this.DeleteIngredient = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // IngredientName
            // 
            this.IngredientName.Location = new System.Drawing.Point(3, 4);
            this.IngredientName.Name = "IngredientName";
            this.IngredientName.Size = new System.Drawing.Size(283, 23);
            this.IngredientName.TabIndex = 0;
            // 
            // PlusIngredient
            // 
            this.PlusIngredient.Location = new System.Drawing.Point(292, 4);
            this.PlusIngredient.Name = "PlusIngredient";
            this.PlusIngredient.Size = new System.Drawing.Size(38, 23);
            this.PlusIngredient.TabIndex = 1;
            this.PlusIngredient.Text = "➕";
            this.PlusIngredient.UseVisualStyleBackColor = true;
            this.PlusIngredient.Click += new System.EventHandler(this.PlusIngredient_Click);
            // 
            // MinusIngredient
            // 
            this.MinusIngredient.Location = new System.Drawing.Point(336, 4);
            this.MinusIngredient.Name = "MinusIngredient";
            this.MinusIngredient.Size = new System.Drawing.Size(36, 23);
            this.MinusIngredient.TabIndex = 2;
            this.MinusIngredient.Text = "➖";
            this.MinusIngredient.UseVisualStyleBackColor = true;
            this.MinusIngredient.Click += new System.EventHandler(this.MinusIngredient_Click);
            // 
            // DeleteIngredient
            // 
            this.DeleteIngredient.Location = new System.Drawing.Point(378, 5);
            this.DeleteIngredient.Name = "DeleteIngredient";
            this.DeleteIngredient.Size = new System.Drawing.Size(64, 23);
            this.DeleteIngredient.TabIndex = 3;
            this.DeleteIngredient.Text = "Удалить";
            this.DeleteIngredient.UseVisualStyleBackColor = true;
            this.DeleteIngredient.Click += new System.EventHandler(this.DeleteIngredient_Click);
            // 
            // IngredientsPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Bisque;
            this.Controls.Add(this.DeleteIngredient);
            this.Controls.Add(this.MinusIngredient);
            this.Controls.Add(this.PlusIngredient);
            this.Controls.Add(this.IngredientName);
            this.Name = "IngredientsPanel";
            this.Size = new System.Drawing.Size(445, 31);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label IngredientName;
        private System.Windows.Forms.Button PlusIngredient;
        private System.Windows.Forms.Button MinusIngredient;
        private System.Windows.Forms.Button DeleteIngredient;
    }
}
