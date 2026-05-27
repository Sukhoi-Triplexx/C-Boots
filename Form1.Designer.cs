namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            btnguest = new Button();
            btnlogin = new Button();
            label1 = new Label();
            pass = new TextBox();
            Логин = new Label();
            login = new TextBox();
            checkBox1 = new CheckBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(checkBox1);
            panel1.Controls.Add(btnguest);
            panel1.Controls.Add(btnlogin);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pass);
            panel1.Controls.Add(Логин);
            panel1.Controls.Add(login);
            panel1.Location = new Point(207, 118);
            panel1.Name = "panel1";
            panel1.Size = new Size(363, 195);
            panel1.TabIndex = 1;
            // 
            // btnguest
            // 
            btnguest.FlatStyle = FlatStyle.Flat;
            btnguest.Location = new Point(142, 144);
            btnguest.Name = "btnguest";
            btnguest.Size = new Size(127, 37);
            btnguest.TabIndex = 5;
            btnguest.Text = "Войти как гость";
            btnguest.UseVisualStyleBackColor = true;
            btnguest.Click += btnguest_Click;
            // 
            // btnlogin
            // 
            btnlogin.FlatStyle = FlatStyle.Popup;
            btnlogin.Location = new Point(42, 144);
            btnlogin.Name = "btnlogin";
            btnlogin.Size = new Size(103, 37);
            btnlogin.TabIndex = 4;
            btnlogin.Text = "Войти";
            btnlogin.UseVisualStyleBackColor = true;
            btnlogin.Click += btnlogin_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(42, 91);
            label1.Name = "label1";
            label1.Size = new Size(63, 21);
            label1.TabIndex = 3;
            label1.Text = "Пароль";
            // 
            // pass
            // 
            pass.Cursor = Cursors.IBeam;
            pass.ForeColor = SystemColors.MenuHighlight;
            pass.Location = new Point(42, 115);
            pass.Name = "pass";
            pass.PasswordChar = '•';
            pass.Size = new Size(148, 23);
            pass.TabIndex = 2;
            pass.TextChanged += pass_TextChanged;
            // 
            // Логин
            // 
            Логин.AutoSize = true;
            Логин.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Логин.Location = new Point(42, 31);
            Логин.Name = "Логин";
            Логин.Size = new Size(54, 21);
            Логин.TabIndex = 1;
            Логин.Text = "Логин";
            // 
            // login
            // 
            login.BorderStyle = BorderStyle.FixedSingle;
            login.Cursor = Cursors.IBeam;
            login.Location = new Point(42, 55);
            login.Name = "login";
            login.Size = new Size(148, 23);
            login.TabIndex = 0;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(200, 117);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(119, 19);
            checkBox1.TabIndex = 6;
            checkBox1.Text = "Показать пароль";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnguest;
        private Button btnlogin;
        private Label label1;
        private TextBox pass;
        private Label Логин;
        private TextBox login;
        private CheckBox checkBox1;
    }
}
