namespace PIzzaConstructor
{
    partial class PizzaBuilder
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.comboSize = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.comboBase = new System.Windows.Forms.ComboBox();
            this.basePrice = new System.Windows.Forms.Label();
            this.Ingridients = new System.Windows.Forms.GroupBox();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.LblNewIngredient = new System.Windows.Forms.Label();
            this.comboIngredient = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.comboBorder = new System.Windows.Forms.ComboBox();
            this.BorderPrice = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.LblTotalPrice = new System.Windows.Forms.Label();
            this.Confirm = new System.Windows.Forms.Button();
            this.Cancel = new System.Windows.Forms.Button();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.AddIngredient = new System.Windows.Forms.Button();
            this.Ingridients.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.SuspendLayout();
            // 
            // comboSize
            // 
            this.comboSize.BackColor = System.Drawing.Color.DarkOrange;
            this.comboSize.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.comboSize.ForeColor = System.Drawing.SystemColors.WindowText;
            this.comboSize.FormattingEnabled = true;
            this.comboSize.Location = new System.Drawing.Point(292, 45);
            this.comboSize.Name = "comboSize";
            this.comboSize.Size = new System.Drawing.Size(212, 21);
            this.comboSize.TabIndex = 0;
            this.comboSize.SelectedIndexChanged += new System.EventHandler(this.comboSize_SelectedIndexChanged_1);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DarkOrange;
            this.label1.Location = new System.Drawing.Point(12, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(249, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "Выберите размер:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.DarkOrange;
            this.label2.Location = new System.Drawing.Point(12, 79);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(249, 23);
            this.label2.TabIndex = 2;
            this.label2.Text = "Выберите основу:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // comboBase
            // 
            this.comboBase.BackColor = System.Drawing.Color.DarkOrange;
            this.comboBase.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.comboBase.ForeColor = System.Drawing.SystemColors.WindowText;
            this.comboBase.FormattingEnabled = true;
            this.comboBase.Location = new System.Drawing.Point(292, 81);
            this.comboBase.Name = "comboBase";
            this.comboBase.Size = new System.Drawing.Size(212, 21);
            this.comboBase.TabIndex = 3;
            this.comboBase.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
            // 
            // basePrice
            // 
            this.basePrice.BackColor = System.Drawing.Color.DarkOrange;
            this.basePrice.Location = new System.Drawing.Point(537, 81);
            this.basePrice.Name = "basePrice";
            this.basePrice.Size = new System.Drawing.Size(89, 21);
            this.basePrice.TabIndex = 5;
            this.basePrice.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Ingridients
            // 
            this.Ingridients.BackColor = System.Drawing.Color.DarkOrange;
            this.Ingridients.Controls.Add(this.flowLayoutPanel1);
            this.Ingridients.Location = new System.Drawing.Point(15, 124);
            this.Ingridients.Name = "Ingridients";
            this.Ingridients.Size = new System.Drawing.Size(462, 205);
            this.Ingridients.TabIndex = 6;
            this.Ingridients.TabStop = false;
            this.Ingridients.Text = "Ингредиенты";
            this.Ingridients.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Location = new System.Drawing.Point(7, 20);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(446, 179);
            this.flowLayoutPanel1.TabIndex = 0;
            // 
            // LblNewIngredient
            // 
            this.LblNewIngredient.BackColor = System.Drawing.Color.DarkOrange;
            this.LblNewIngredient.Location = new System.Drawing.Point(508, 124);
            this.LblNewIngredient.Name = "LblNewIngredient";
            this.LblNewIngredient.Size = new System.Drawing.Size(100, 28);
            this.LblNewIngredient.TabIndex = 7;
            this.LblNewIngredient.Text = "Новый \r\nингредиент";
            this.LblNewIngredient.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.LblNewIngredient.Click += new System.EventHandler(this.label3_Click_1);
            // 
            // comboIngredient
            // 
            this.comboIngredient.BackColor = System.Drawing.Color.DarkOrange;
            this.comboIngredient.FormattingEnabled = true;
            this.comboIngredient.Location = new System.Drawing.Point(483, 155);
            this.comboIngredient.Name = "comboIngredient";
            this.comboIngredient.Size = new System.Drawing.Size(143, 21);
            this.comboIngredient.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.DarkOrange;
            this.label4.Location = new System.Drawing.Point(12, 365);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(249, 23);
            this.label4.TabIndex = 9;
            this.label4.Text = "Выберите бортик:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // comboBorder
            // 
            this.comboBorder.BackColor = System.Drawing.Color.DarkOrange;
            this.comboBorder.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.comboBorder.ForeColor = System.Drawing.SystemColors.WindowText;
            this.comboBorder.FormattingEnabled = true;
            this.comboBorder.Location = new System.Drawing.Point(292, 367);
            this.comboBorder.Name = "comboBorder";
            this.comboBorder.Size = new System.Drawing.Size(212, 21);
            this.comboBorder.TabIndex = 10;
            this.comboBorder.SelectedIndexChanged += new System.EventHandler(this.comboBorder_SelectedIndexChanged);
            // 
            // BorderPrice
            // 
            this.BorderPrice.BackColor = System.Drawing.Color.DarkOrange;
            this.BorderPrice.Location = new System.Drawing.Point(537, 365);
            this.BorderPrice.Name = "BorderPrice";
            this.BorderPrice.Size = new System.Drawing.Size(89, 21);
            this.BorderPrice.TabIndex = 11;
            this.BorderPrice.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.DarkOrange;
            this.label5.Location = new System.Drawing.Point(12, 413);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(249, 23);
            this.label5.TabIndex = 12;
            this.label5.Text = "Итоговая цена :\r\n";
            this.label5.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // LblTotalPrice
            // 
            this.LblTotalPrice.BackColor = System.Drawing.Color.DarkOrange;
            this.LblTotalPrice.Location = new System.Drawing.Point(292, 413);
            this.LblTotalPrice.Name = "LblTotalPrice";
            this.LblTotalPrice.Size = new System.Drawing.Size(212, 23);
            this.LblTotalPrice.TabIndex = 13;
            this.LblTotalPrice.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Confirm
            // 
            this.Confirm.BackColor = System.Drawing.Color.LimeGreen;
            this.Confirm.Location = new System.Drawing.Point(85, 452);
            this.Confirm.Name = "Confirm";
            this.Confirm.Size = new System.Drawing.Size(176, 37);
            this.Confirm.TabIndex = 14;
            this.Confirm.Text = "Добавить в корзину";
            this.Confirm.UseVisualStyleBackColor = false;
            this.Confirm.Click += new System.EventHandler(this.Confirm_Click);
            // 
            // Cancel
            // 
            this.Cancel.BackColor = System.Drawing.Color.Red;
            this.Cancel.Location = new System.Drawing.Point(292, 452);
            this.Cancel.Name = "Cancel";
            this.Cancel.Size = new System.Drawing.Size(176, 37);
            this.Cancel.TabIndex = 15;
            this.Cancel.Text = "Отмена";
            this.Cancel.UseVisualStyleBackColor = false;
            this.Cancel.Click += new System.EventHandler(this.Cancel_Click);
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(632, 156);
            this.numericUpDown1.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numericUpDown1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(28, 20);
            this.numericUpDown1.TabIndex = 16;
            this.numericUpDown1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // AddIngredient
            // 
            this.AddIngredient.BackColor = System.Drawing.Color.DarkOrange;
            this.AddIngredient.Location = new System.Drawing.Point(483, 207);
            this.AddIngredient.Name = "AddIngredient";
            this.AddIngredient.Size = new System.Drawing.Size(166, 23);
            this.AddIngredient.TabIndex = 17;
            this.AddIngredient.Text = "Добавить";
            this.AddIngredient.UseVisualStyleBackColor = false;
            this.AddIngredient.Click += new System.EventHandler(this.AddIngredient_Click);
            // 
            // PizzaBuilder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Bisque;
            this.ClientSize = new System.Drawing.Size(661, 501);
            this.Controls.Add(this.AddIngredient);
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.Cancel);
            this.Controls.Add(this.Confirm);
            this.Controls.Add(this.LblTotalPrice);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.BorderPrice);
            this.Controls.Add(this.comboBorder);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.comboIngredient);
            this.Controls.Add(this.LblNewIngredient);
            this.Controls.Add(this.Ingridients);
            this.Controls.Add(this.basePrice);
            this.Controls.Add(this.comboBase);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboSize);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "PizzaBuilder";
            this.Text = "PizzaBuilder";
            this.Load += new System.EventHandler(this.PizzaBuilder_Load);
            this.Ingridients.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox comboSize;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBase;
        private System.Windows.Forms.Label basePrice;
        private System.Windows.Forms.GroupBox Ingridients;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label LblNewIngredient;
        private System.Windows.Forms.ComboBox comboIngredient;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboBorder;
        private System.Windows.Forms.Label BorderPrice;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label LblTotalPrice;
        private System.Windows.Forms.Button Confirm;
        private System.Windows.Forms.Button Cancel;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Button AddIngredient;
    }
}