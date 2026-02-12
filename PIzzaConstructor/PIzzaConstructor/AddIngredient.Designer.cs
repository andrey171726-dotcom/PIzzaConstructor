namespace PIzzaConstructor
{
    partial class AddIngredient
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
            this.label1 = new System.Windows.Forms.Label();
            this.NameNewIngredient = new System.Windows.Forms.TextBox();
            this.IngredientNewTitle = new System.Windows.Forms.Label();
            this.BorderNewTittle = new System.Windows.Forms.Label();
            this.BaseNewTitle = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.NameNewBorder = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.NameNewBase = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.PriceNewIngredient = new System.Windows.Forms.NumericUpDown();
            this.PriceNewBorder = new System.Windows.Forms.NumericUpDown();
            this.PriceNewBase = new System.Windows.Forms.NumericUpDown();
            this.AllowedPizzaNewBorder = new System.Windows.Forms.CheckedListBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.PriceNewIngredient)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PriceNewBorder)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PriceNewBase)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(35, 53);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Название:";
            // 
            // NameNewIngredient
            // 
            this.NameNewIngredient.BackColor = System.Drawing.Color.DarkOrange;
            this.NameNewIngredient.Location = new System.Drawing.Point(128, 50);
            this.NameNewIngredient.Name = "NameNewIngredient";
            this.NameNewIngredient.Size = new System.Drawing.Size(441, 20);
            this.NameNewIngredient.TabIndex = 1;
            // 
            // IngredientNewTitle
            // 
            this.IngredientNewTitle.BackColor = System.Drawing.Color.DarkOrange;
            this.IngredientNewTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.IngredientNewTitle.Location = new System.Drawing.Point(9, 9);
            this.IngredientNewTitle.Name = "IngredientNewTitle";
            this.IngredientNewTitle.Size = new System.Drawing.Size(207, 29);
            this.IngredientNewTitle.TabIndex = 2;
            this.IngredientNewTitle.Text = "Ингредиент ";
            // 
            // BorderNewTittle
            // 
            this.BorderNewTittle.BackColor = System.Drawing.Color.DarkOrange;
            this.BorderNewTittle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.BorderNewTittle.Location = new System.Drawing.Point(9, 139);
            this.BorderNewTittle.Name = "BorderNewTittle";
            this.BorderNewTittle.Size = new System.Drawing.Size(207, 29);
            this.BorderNewTittle.TabIndex = 3;
            this.BorderNewTittle.Text = "Бортик";
            this.BorderNewTittle.Click += new System.EventHandler(this.label3_Click);
            // 
            // BaseNewTitle
            // 
            this.BaseNewTitle.BackColor = System.Drawing.Color.DarkOrange;
            this.BaseNewTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.BaseNewTitle.Location = new System.Drawing.Point(9, 335);
            this.BaseNewTitle.Name = "BaseNewTitle";
            this.BaseNewTitle.Size = new System.Drawing.Size(207, 29);
            this.BaseNewTitle.TabIndex = 4;
            this.BaseNewTitle.Text = "Основа";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(35, 192);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 13);
            this.label5.TabIndex = 5;
            this.label5.Text = "Название:";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // NameNewBorder
            // 
            this.NameNewBorder.BackColor = System.Drawing.Color.DarkOrange;
            this.NameNewBorder.Location = new System.Drawing.Point(128, 189);
            this.NameNewBorder.Name = "NameNewBorder";
            this.NameNewBorder.Size = new System.Drawing.Size(441, 20);
            this.NameNewBorder.TabIndex = 6;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(35, 384);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 13);
            this.label6.TabIndex = 7;
            this.label6.Text = "Название:";
            // 
            // NameNewBase
            // 
            this.NameNewBase.BackColor = System.Drawing.Color.DarkOrange;
            this.NameNewBase.Location = new System.Drawing.Point(128, 381);
            this.NameNewBase.Name = "NameNewBase";
            this.NameNewBase.Size = new System.Drawing.Size(441, 20);
            this.NameNewBase.TabIndex = 8;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(41, 94);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(36, 13);
            this.label7.TabIndex = 9;
            this.label7.Text = "Цена:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(41, 237);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(36, 13);
            this.label8.TabIndex = 11;
            this.label8.Text = "Цена:";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(41, 420);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(36, 13);
            this.label9.TabIndex = 13;
            this.label9.Text = "Цена:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(35, 286);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(90, 26);
            this.label10.TabIndex = 15;
            this.label10.Text = "Совместиммые \r\n        Пиццы";
            // 
            // PriceNewIngredient
            // 
            this.PriceNewIngredient.AutoSize = true;
            this.PriceNewIngredient.Location = new System.Drawing.Point(128, 92);
            this.PriceNewIngredient.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.PriceNewIngredient.Name = "PriceNewIngredient";
            this.PriceNewIngredient.Size = new System.Drawing.Size(88, 20);
            this.PriceNewIngredient.TabIndex = 17;
            this.PriceNewIngredient.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // PriceNewBorder
            // 
            this.PriceNewBorder.Location = new System.Drawing.Point(128, 230);
            this.PriceNewBorder.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.PriceNewBorder.Name = "PriceNewBorder";
            this.PriceNewBorder.Size = new System.Drawing.Size(88, 20);
            this.PriceNewBorder.TabIndex = 18;
            // 
            // PriceNewBase
            // 
            this.PriceNewBase.Location = new System.Drawing.Point(128, 413);
            this.PriceNewBase.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.PriceNewBase.Name = "PriceNewBase";
            this.PriceNewBase.Size = new System.Drawing.Size(88, 20);
            this.PriceNewBase.TabIndex = 19;
            // 
            // AllowedPizzaNewBorder
            // 
            this.AllowedPizzaNewBorder.BackColor = System.Drawing.SystemColors.Window;
            this.AllowedPizzaNewBorder.FormattingEnabled = true;
            this.AllowedPizzaNewBorder.Items.AddRange(new object[] {
            "Маргарита ",
            "Пепперони",
            "4 сыра",
            "Гавайская",
            "Барбекю",
            "Грибная"});
            this.AllowedPizzaNewBorder.Location = new System.Drawing.Point(131, 274);
            this.AllowedPizzaNewBorder.MultiColumn = true;
            this.AllowedPizzaNewBorder.Name = "AllowedPizzaNewBorder";
            this.AllowedPizzaNewBorder.Size = new System.Drawing.Size(291, 49);
            this.AllowedPizzaNewBorder.TabIndex = 20;
            this.AllowedPizzaNewBorder.SelectedIndexChanged += new System.EventHandler(this.checkedListBox1_SelectedIndexChanged);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.DarkOrange;
            this.button1.Location = new System.Drawing.Point(229, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(149, 24);
            this.button1.TabIndex = 21;
            this.button1.Text = "Добавить";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.DarkOrange;
            this.button2.Location = new System.Drawing.Point(229, 142);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(149, 24);
            this.button2.TabIndex = 22;
            this.button2.Text = "Добавить";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.DarkOrange;
            this.button3.Location = new System.Drawing.Point(229, 338);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(149, 24);
            this.button3.TabIndex = 23;
            this.button3.Text = "Добавить";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // AddIngredient
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Bisque;
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.AllowedPizzaNewBorder);
            this.Controls.Add(this.PriceNewBase);
            this.Controls.Add(this.PriceNewBorder);
            this.Controls.Add(this.PriceNewIngredient);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.NameNewBase);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.NameNewBorder);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.BaseNewTitle);
            this.Controls.Add(this.BorderNewTittle);
            this.Controls.Add(this.IngredientNewTitle);
            this.Controls.Add(this.NameNewIngredient);
            this.Controls.Add(this.label1);
            this.Name = "AddIngredient";
            this.Size = new System.Drawing.Size(603, 486);
            ((System.ComponentModel.ISupportInitialize)(this.PriceNewIngredient)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PriceNewBorder)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PriceNewBase)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox NameNewIngredient;
        private System.Windows.Forms.Label IngredientNewTitle;
        private System.Windows.Forms.Label BorderNewTittle;
        private System.Windows.Forms.Label BaseNewTitle;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox NameNewBorder;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox NameNewBase;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.NumericUpDown PriceNewIngredient;
        private System.Windows.Forms.NumericUpDown PriceNewBorder;
        private System.Windows.Forms.NumericUpDown PriceNewBase;
        private System.Windows.Forms.CheckedListBox AllowedPizzaNewBorder;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
    }
}
