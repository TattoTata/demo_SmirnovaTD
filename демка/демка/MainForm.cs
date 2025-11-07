using OOO_Obuv.Database;
using OOO_Obuv.Models;
using System;
using System.Windows.Forms;

namespace OOO_Obuv
{
    public partial class MainForm : Form
    {
        private User currentUser;
        private List<Product> products;
        private string currentSearch = "";
        private string currentSupplierFilter = "Все поставщики";
        private string currentSort = "";

        public MainForm(User user)
        {
            currentUser = user;
            InitializeComponent();
            ApplyStyles();
            LoadProducts();
            SetupUserInterface();
        }

        private void ApplyStyles()
        {
            this.BackColor = Color.White;
            this.Font = new Font("Times New Roman", 10);
            this.Text = $"ООО Обувь - {currentUser.FullName} ({currentUser.RoleName})";
            this.WindowState = FormWindowState.Maximized;
        }

        private void SetupUserInterface()
        {
            lblUserInfo.Text = currentUser.FullName;

            // Настройка видимости элементов в зависимости от роли
            bool isGuest = currentUser.RoleName == "Гость";
            bool isClient = currentUser.RoleName == "Авторизированный клиент";
            bool isManager = currentUser.RoleName == "Менеджер";
            bool isAdmin = currentUser.RoleName == "Администратор";

            txtSearch.Visible = isManager || isAdmin;
            cmbSupplierFilter.Visible = isManager || isAdmin;
            cmbSort.Visible = isManager || isAdmin;
            btnAddProduct.Visible = isAdmin;
            btnOrders.Visible = isManager || isAdmin;

            // Заполнение фильтров
            cmbSupplierFilter.Items.AddRange(DatabaseHelper.GetSuppliers().ToArray());
            cmbSupplierFilter.SelectedIndex = 0;

            cmbSort.Items.AddRange(new string[] {
            "Без сортировки", "Количество по возрастанию", "Количество по убыванию"
        });
            cmbSort.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            products = DatabaseHelper.GetProducts(currentSearch, currentSupplierFilter, currentSort);
            DisplayProducts();
        }

        private void DisplayProducts()
        {
            flowLayoutPanelProducts.Controls.Clear();

            foreach (var product in products)
            {
                var productPanel = CreateProductPanel(product);
                flowLayoutPanelProducts.Controls.Add(productPanel);
            }
        }

        private Panel CreateProductPanel(Product product)
        {
            var panel = new Panel
            {
                Size = new Size(600, 150),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(5)
            };

            // Применяем цвет фона в зависимости от условий
            if (product.StockQuantity == 0)
            {
                panel.BackColor = Color.LightBlue;
            }
            else if (product.Discount > 15)
            {
                panel.BackColor = Color.FromArgb(46, 139, 87);
            }

            // Фото товара
            var pictureBox = new PictureBox
            {
                Size = new Size(120, 120),
                Location = new Point(10, 15),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle
            };

            if (!string.IsNullOrEmpty(product.PhotoPath) && File.Exists(product.PhotoPath))
            {
                pictureBox.Image = Image.FromFile(product.PhotoPath);
            }
            else
            {
                //pictureBox.Image = Properties.Resources.picture; // Заглушка
            }

            // Информация о товаре
            var lblCategoryName = new Label
            {
                Text = $"{product.CategoryName} | {product.ProductName}",
                Location = new Point(140, 10),
                Size = new Size(440, 20),
                Font = new Font("Times New Roman", 11, FontStyle.Bold)
            };

            var lblDescription = new Label
            {
                Text = $"Описание товара: {product.Description}",
                Location = new Point(140, 35),
                Size = new Size(440, 16),
                AutoSize = false
            };

            var lblManufacturer = new Label
            {
                Text = $"Производитель: {product.ManufacturerName}",
                Location = new Point(140, 55),
                Size = new Size(440, 16),
                AutoSize = false
            };

            var lblSupplier = new Label
            {
                Text = $"Поставщик: {product.SupplierName}",
                Location = new Point(140, 75),
                Size = new Size(440, 16),
                AutoSize = false
            };

            var lblPrice = new Label
            {
                Location = new Point(140, 95),
                Size = new Size(200, 16),
                AutoSize = false
            };

            if (product.Discount > 0)
            {
                lblPrice.Text = $"{product.Price:C} → {product.FinalPrice:C}";
                lblPrice.ForeColor = Color.Red;
                lblPrice.Font = new Font(lblPrice.Font, FontStyle.Strikeout);
            }
            else
            {
                lblPrice.Text = $"Цена: {product.Price:C}";
                lblPrice.ForeColor = Color.Black;
            }

            var lblUnit = new Label
            {
                Text = $"Единица измерения: {product.Unit}",
                Location = new Point(350, 95),
                Size = new Size(230, 16),
                AutoSize = false
            };

            var lblQuantity = new Label
            {
                Text = $"Количество на складе: {product.StockQuantity}",
                Location = new Point(140, 115),
                Size = new Size(200, 16),
                AutoSize = false
            };

            var lblDiscount = new Label
            {
                Text = $"Действующая скидка: {product.Discount}%",
                Location = new Point(350, 115),
                Size = new Size(230, 16),
                AutoSize = false
            };

            // Добавляем обработчик клика для редактирования (только для администратора)
            if (currentUser.RoleName == "Администратор")
            {
                panel.Cursor = Cursors.Hand;
                panel.Click += (s, e) => EditProduct(product);
            }

            panel.Controls.AddRange(new Control[] {
            pictureBox, lblCategoryName, lblDescription, lblManufacturer,
            lblSupplier, lblPrice, lblUnit, lblQuantity, lblDiscount
        });

            return panel;
        }

        private void EditProduct(Product product)
        {
            var editForm = new ProductEditForm(product);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadProducts(); // Обновляем список после редактирования
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            currentSearch = txtSearch.Text;
            LoadProducts();
        }

        private void cmbSupplierFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentSupplierFilter = cmbSupplierFilter.SelectedItem.ToString();
            LoadProducts();
        }

        private void cmbSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbSort.SelectedIndex)
            {
                case 1: currentSort = "QuantityAsc"; break;
                case 2: currentSort = "QuantityDesc"; break;
                default: currentSort = ""; break;
            }
            LoadProducts();
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            var editForm = new ProductEditForm();
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadProducts();
            }
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            //var ordersForm = new OrdersForm();
            //ordersForm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}