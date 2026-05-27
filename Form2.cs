using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinFormsApp1.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace WinFormsApp1
{

    public partial class Form2 : Form
    {

        private readonly FootwearStoreDbContext db = new FootwearStoreDbContext();
        public string role = "";
        public Form2()
        {
            InitializeComponent();
        }


        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            if (role == "Гость")
            {
                add.Visible = false;
                cmb.Visible = false;
                textBox1.Visible = false;
                del.Visible = false;
            }
            MessageBox.Show($"Вы воши как: {role}", "Error");
            using (var db = new FootwearStoreDbContext())
            {

                dataGridView.DataSource = db.Products.ToList();
                //shoes_update();
            }
            comboBox1_SelectedIndexChanged(this, e);

        }

        private void shoes_update()
        {
            dataGridView.DataSource = null;
            dataGridView.DataSource = db.Products.ToList();
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void add_Click(object sender, EventArgs e)
        {
            Form3 formsadd = new Form3();
            if (formsadd.ShowDialog() == DialogResult.OK)
            {

                shoes_update();
            }

        }

        private void del_Click(object sender, EventArgs e)
        {
            dataGridView.DataSource = db.Products.ToList();
            Product selected = (Product)dataGridView.CurrentRow.DataBoundItem;
            DialogResult result = MessageBox.Show(
                "УВЕРЕН?!?!?!",
                "Подтвердите",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                db.Products.Remove(selected);
                db.SaveChanges();
                shoes_update();
            }
            else
            {
                MessageBox.Show("Выберите строку!", "Error", MessageBoxButtons.OK);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmb.Items.Add("Все производители");
            var manuf = db.Products.Select(p => p.ProductManufacturer).Distinct().ToList();
            cmb.Items.AddRange(manuf.ToArray());
            cmb.SelectedIndex = 0;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            using (FootwearStoreDbContext db = new FootwearStoreDbContext())
            {
                var query = db.Products.AsQueryable();
                query = query.Where(p => (p.ProductName.ToLower().Contains(textBox1.Text)) || (p.ProductDescription.ToLower().Contains(textBox1.Text)) || 
                (p.ProductName.ToLower().Contains(textBox1.Text)));
                dataGridView.DataSource = query.ToList();
            }

            
        }
    }

}
