using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinFormsApp1.Models;

namespace WinFormsApp1
{

    public partial class Form3 : Form
    {
        //[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        // public Shoe NewShoes { get; set; } = null!;

        private readonly FootwearStoreDbContext db = new FootwearStoreDbContext();
        public Form3()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            try
            {
                if (String.IsNullOrEmpty(art.Text) || String.IsNullOrEmpty(name.Text) || String.IsNullOrEmpty(price.Text))
                {
                    MessageBox.Show("Заполните поля", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    Product newproduct = new Product
                    {
                        ProductName = name.Text,
                        ProductCost = Convert.ToDecimal(price.Text),
                        ProductManufacturer = manufacturer.Text,
                        ProductArticleNumber = art.Text,
                        ProductCategory = category.Text,
                        ProductDescription = desc.Text,
                        UnitOfMeasurement = "шт.",
                        ProductProvider = "Обувь для вас",
                        ProductDiscountAmount = 0,       // Скидка по умолчанию 0%
                        ProductQuantityInStock = 10,     // Количество на складе по умолчанию 10 шт.
                        ProductImage = null

                    };
                    db.Products.Add(newproduct);
                    db.SaveChanges();
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
                catch
                {
                    MessageBox.Show("ошибка при создании!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
        
}


private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
