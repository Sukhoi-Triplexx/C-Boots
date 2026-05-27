namespace WinFormsApp1
{
    partial class Form2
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
            dataGridView = new DataGridView();
            add = new Button();
            del = new Button();
            cmb = new ComboBox();
            textBox1 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // dataGridView
            // 
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(176, 198);
            dataGridView.Name = "dataGridView";
            dataGridView.Size = new Size(794, 410);
            dataGridView.TabIndex = 0;
            // 
            // add
            // 
            add.Location = new Point(176, 142);
            add.Name = "add";
            add.Size = new Size(217, 50);
            add.TabIndex = 1;
            add.Text = "Добавить товар";
            add.UseVisualStyleBackColor = true;
            add.Click += add_Click;
            // 
            // del
            // 
            del.BackColor = SystemColors.Info;
            del.Location = new Point(410, 142);
            del.Name = "del";
            del.Size = new Size(191, 51);
            del.TabIndex = 2;
            del.Text = "удалить";
            del.UseVisualStyleBackColor = false;
            del.Click += del_Click;
            // 
            // cmb
            // 
            cmb.FormattingEnabled = true;
            cmb.Location = new Point(607, 142);
            cmb.Name = "cmb";
            cmb.Size = new Size(363, 23);
            cmb.TabIndex = 3;
            cmb.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(607, 171);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(363, 23);
            textBox1.TabIndex = 4;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(1214, 643);
            Controls.Add(textBox1);
            Controls.Add(cmb);
            Controls.Add(del);
            Controls.Add(add);
            Controls.Add(dataGridView);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dataGridView;
        private Button add;
        private Button del;
        private ComboBox cmb;
        private TextBox textBox1;
    }
}