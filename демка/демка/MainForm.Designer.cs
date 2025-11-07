namespace OOO_Obuv
{
    partial class MainForm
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
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Text = "MainForm";
            this.panelHeader = new Panel();
            this.lblUserInfo = new Label();
            this.btnLogout = new Button();
            this.panelControls = new Panel();
            this.txtSearch = new TextBox();
            this.cmbSupplierFilter = new ComboBox();
            this.cmbSort = new ComboBox();
            this.btnAddProduct = new Button();
            this.btnOrders = new Button();
            this.flowLayoutPanelProducts = new FlowLayoutPanel();
            this.scrollBar = new VScrollBar();

            // panelHeader
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Height = 50;
            this.panelHeader.BackColor = Color.FromArgb(127, 255, 0);

            // lblUserInfo
            this.lblUserInfo.AutoSize = true;
            this.lblUserInfo.Location = new Point(10, 15);
            this.lblUserInfo.Font = new Font("Times New Roman", 11, FontStyle.Bold);

            // btnLogout
            this.btnLogout.Text = "Выйти";
            this.btnLogout.Size = new Size(80, 30);
            this.btnLogout.Location = new Point(700, 10);
            this.btnLogout.BackColor = Color.FromArgb(0, 250, 154);
            this.btnLogout.Click += btnLogout_Click;

            this.panelHeader.Controls.AddRange(new Control[] { lblUserInfo, btnLogout });

            // panelControls
            this.panelControls.Dock = DockStyle.Top;
            this.panelControls.Height = 40;
            this.panelControls.BackColor = Color.White;

            this.txtSearch.PlaceholderText = "Поиск...";
            this.txtSearch.Size = new Size(200, 25);
            this.txtSearch.Location = new Point(10, 7);
            this.txtSearch.TextChanged += txtSearch_TextChanged;

            this.cmbSupplierFilter.Size = new Size(150, 25);
            this.cmbSupplierFilter.Location = new Point(220, 7);
            this.cmbSupplierFilter.SelectedIndexChanged += cmbSupplierFilter_SelectedIndexChanged;

            this.cmbSort.Size = new Size(180, 25);
            this.cmbSort.Location = new Point(380, 7);
            this.cmbSort.SelectedIndexChanged += cmbSort_SelectedIndexChanged;

            this.btnAddProduct.Text = "Добавить товар";
            this.btnAddProduct.Size = new Size(120, 25);
            this.btnAddProduct.Location = new Point(570, 7);
            this.btnAddProduct.BackColor = Color.FromArgb(0, 250, 154);
            this.btnAddProduct.Click += btnAddProduct_Click;

            this.btnOrders.Text = "Заказы";
            this.btnOrders.Size = new Size(80, 25);
            this.btnOrders.Location = new Point(700, 7);
            this.btnOrders.BackColor = Color.FromArgb(0, 250, 154);
            this.btnOrders.Click += btnOrders_Click;

            this.panelControls.Controls.AddRange(new Control[] {
            txtSearch, cmbSupplierFilter, cmbSort, btnAddProduct, btnOrders
        });

            // flowLayoutPanelProducts
            this.flowLayoutPanelProducts.Dock = DockStyle.Fill;
            this.flowLayoutPanelProducts.AutoScroll = true;
            this.flowLayoutPanelProducts.Padding = new Padding(10);

            this.Controls.AddRange(new Control[] {
            panelHeader, panelControls, flowLayoutPanelProducts
        });
        }

        #endregion
        private Panel panelHeader;
        private Label lblUserInfo;
        private Button btnLogout;
        private Panel panelControls;
        private TextBox txtSearch;
        private ComboBox cmbSupplierFilter;
        private ComboBox cmbSort;
        private Button btnAddProduct;
        private Button btnOrders;
        private FlowLayoutPanel flowLayoutPanelProducts;
        private VScrollBar scrollBar;
    }
}