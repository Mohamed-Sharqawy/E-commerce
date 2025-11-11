using E_commerce.DTOs.ProductDTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace E_commerce.Presentation
{
    public partial class AddNewProductForm : Form
    {
        public CreateProductDto NewProduct { get; private set; }
        public AddNewProductForm()
        {
            InitializeComponent();
            SetFormBackgroundImage();
        }
        private void SetFormBackgroundImage()
        {
            try
            {
                this.BackgroundImage = Properties.Resources.add;
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading background image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtPrice.Text) || decimal.Parse(txtPrice.Text) < 0 || int.Parse(txtStock.Text) < 0)
            {
                MessageBox.Show("Please fill all required fields correctly");
                return;
            }

            NewProduct = new CreateProductDto
            {
                Product_Name = txtName.Text,
                Pro_Description = txtDescription.Text,
                Product_Price = decimal.Parse(txtPrice.Text),
                Stock = int.Parse(txtStock.Text),
                ImagePath = txtImage.Text
            };

            DialogResult = DialogResult.OK; // علشان الفورم الأساسي يعرف إنه حفظ
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Select Product Image";
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedFilePath = openFileDialog.FileName;

                    // Create Media folder if not exists
                    string mediaFolder = Path.Combine(path1: AppDomain.CurrentDomain.BaseDirectory, "Media");
                    if (!Directory.Exists(mediaFolder))
                    {
                        Directory.CreateDirectory(mediaFolder);
                    }

                    // Copy file to Media folder
                    string fileName = Path.GetFileName(selectedFilePath);
                    string destPath = Path.Combine(mediaFolder, fileName);
                    File.Copy(selectedFilePath, destPath, true); // overwrite if exists

                    // Save relative path to textbox (and database later)
                    txtImage.Text = Path.Combine("Media", fileName);
                }
            }
        }
    }
}
