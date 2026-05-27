namespace WinFormsApp1
{
    partial class Form3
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
            art = new TextBox();
            name = new TextBox();
            price = new TextBox();
            btnadd = new Button();
            category = new TextBox();
            manufacturer = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            desc = new TextBox();
            label6 = new Label();
            SuspendLayout();
            // 
            // art
            // 
            art.Location = new Point(199, 160);
            art.Name = "art";
            art.Size = new Size(187, 23);
            art.TabIndex = 0;
            art.TextChanged += textBox1_TextChanged;
            // 
            // name
            // 
            name.Location = new Point(199, 189);
            name.Name = "name";
            name.Size = new Size(187, 23);
            name.TabIndex = 0;
            name.TextChanged += textBox1_TextChanged;
            // 
            // price
            // 
            price.Location = new Point(199, 218);
            price.Name = "price";
            price.Size = new Size(187, 23);
            price.TabIndex = 0;
            price.TextChanged += textBox1_TextChanged;
            // 
            // btnadd
            // 
            btnadd.Location = new Point(198, 118);
            btnadd.Name = "btnadd";
            btnadd.Size = new Size(188, 36);
            btnadd.TabIndex = 3;
            btnadd.Text = "Сохранить";
            btnadd.UseVisualStyleBackColor = true;
            btnadd.Click += btnadd_Click;
            // 
            // category
            // 
            category.Location = new Point(198, 247);
            category.Name = "category";
            category.Size = new Size(187, 23);
            category.TabIndex = 0;
            category.TextChanged += textBox1_TextChanged;
            // 
            // manufacturer
            // 
            manufacturer.Location = new Point(198, 276);
            manufacturer.Name = "manufacturer";
            manufacturer.Size = new Size(187, 23);
            manufacturer.TabIndex = 0;
            manufacturer.TextChanged += textBox1_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(402, 163);
            label1.Name = "label1";
            label1.Size = new Size(53, 15);
            label1.TabIndex = 4;
            label1.Text = "Артикул";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(402, 192);
            label2.Name = "label2";
            label2.Size = new Size(90, 15);
            label2.TabIndex = 4;
            label2.Text = "Наименование";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(402, 221);
            label3.Name = "label3";
            label3.Size = new Size(35, 15);
            label3.TabIndex = 4;
            label3.Text = "Цена";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(402, 250);
            label4.Name = "label4";
            label4.Size = new Size(63, 15);
            label4.TabIndex = 4;
            label4.Text = "Категория";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(402, 279);
            label5.Name = "label5";
            label5.Size = new Size(92, 15);
            label5.TabIndex = 4;
            label5.Text = "Производитель";
            // 
            // desc
            // 
            desc.Location = new Point(198, 305);
            desc.Name = "desc";
            desc.Size = new Size(187, 23);
            desc.TabIndex = 0;
            desc.TextChanged += textBox1_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(402, 308);
            label6.Name = "label6";
            label6.Size = new Size(62, 15);
            label6.TabIndex = 4;
            label6.Text = "Описание";
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnadd);
            Controls.Add(desc);
            Controls.Add(manufacturer);
            Controls.Add(category);
            Controls.Add(price);
            Controls.Add(name);
            Controls.Add(art);
            Name = "Form3";
            Text = "Form3";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox art;
        private TextBox name;
        private TextBox price;
        private Button btnadd;
        private TextBox category;
        private TextBox manufacturer;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox desc;
        private Label label6;
    }
}