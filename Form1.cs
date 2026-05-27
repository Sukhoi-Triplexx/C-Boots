using System.Data.Common;
using WinFormsApp1.Models;

namespace WinFormsApp1

{
    public partial class Form1 : Form
    {
        public string Role1 = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void pass_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            Control panel = this.Controls.Find("panel1", true).FirstOrDefault();
            string logiin = login.Text.Trim();
            string passw = pass.Text.Trim();

            using (var db = new FootwearStoreDbContext())
            {
                var user = db.Users.FirstOrDefault(u => u.Login == logiin && u.Password == passw);


                if (string.IsNullOrEmpty(logiin) || string.IsNullOrEmpty(passw))
                {
                    MessageBox.Show("Заполните!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


                else if (user != null)
                {
                    MessageBox.Show("Успешный вход!", "Успех!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Form2 mainForm = new Form2();
                    mainForm.role = user.RoleName;
                    this.Hide();
                    mainForm.Show();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnguest_Click(object sender, EventArgs e)
        {
            Form2 form = new Form2();
            form.role = "Гость";
            form.Show();
            this.Hide();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            pass.PasswordChar = checkBox1.Checked ? '\0' : '●';
        }
    }
}
