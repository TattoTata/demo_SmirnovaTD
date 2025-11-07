using OOO_Obuv.Database;
using OOO_Obuv.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOO_Obuv
{
    public partial class ProductEditForm : Form
    {
        private Product currentProduct;
        private bool isEditMode;

        public ProductEditForm(Product product = null)
        {
            isEditMode = product != null;
            currentProduct = product ?? new Product();
            InitializeComponent();
            LoadData();
            ApplyStyles();
        }

        private void ApplyStyles()
        {
            this.BackColor = Color.White;
            this.Font = new Font("Times New Roman", 10);
            this.Text = isEditMode ? "Редактирование товара" : "Добавление товара";
            this.Size = new Size(500, 600);
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void LoadData()
        {
            // Заполняем комбобоксы
            var categories = DatabaseHelper.GetCategories();
            cmbCategory.DataSource = new BindingSource(categories, null);
            cmbCategory.DisplayMember = "Value";
            cmbCategory.ValueMember = "Key";

            var manufacturers = DatabaseHelper.GetManufacturers();
            cmbManufacturer.DataSource = new BindingSource(manufacturers, null);
            cmbManufacturer.DisplayMember = "Value";
            cmbManufacturer.ValueMember = "Key";

            // Если режим редактирования, заполняем поля
            if (isEditMode)
            {
                txtArticle.Text = currentProduct.Article;
                txtProductName.Text = currentProduct.ProductName;
                txtUnit.Text = currentProduct.Unit;
                numPrice.Value = currentProduct.Price;
                cmbCategory.SelectedValue = currentProduct.CategoryID;
                cmbManufacturer.SelectedValue = currentProduct.ManufacturerID;
                numDiscount.Value = currentProduct.Discount;
                numQuantity.Value = currentProduct.StockQuantity;
                txtDescription.Text = currentProduct.Description;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            // Заполняем объект товара
            currentProduct.Article = txtArticle.Text.Trim();
            currentProduct.ProductName = txtProductName.Text.Trim();
            currentProduct.Unit = txtUnit.Text.Trim();
            currentProduct.Price = numPrice.Value;
            currentProduct.CategoryID = (int)cmbCategory.SelectedValue;
            currentProduct.ManufacturerID = (int)cmbManufacturer.SelectedValue;
            currentProduct.Discount = (int)numDiscount.Value;
            currentProduct.StockQuantity = (int)numQuantity.Value;
            currentProduct.Description = txtDescription.Text.Trim();
            currentProduct.SupplierID = 1; // По умолчанию

            bool success;
            if (isEditMode)
            {
                success = DatabaseHelper.UpdateProduct(currentProduct);
            }
            else
            {
                success = DatabaseHelper.AddProduct(currentProduct);
            }

            if (success)
            {
                MessageBox.Show("Данные сохранены успешно", "Успех",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Ошибка при сохранении данных", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtArticle.Text))
            {
                MessageBox.Show("Введите артикул товара", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Введите название товара", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (numPrice.Value <= 0)
            {
                MessageBox.Show("Цена должна быть больше 0", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
