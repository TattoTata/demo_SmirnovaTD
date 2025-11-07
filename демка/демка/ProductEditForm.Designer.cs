namespace OOO_Obuv
{
    partial class ProductEditForm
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
            this.Text = "ProductEditForm";

            this.lblArticle = new Label();
            this.txtArticle = new TextBox();
            this.lblProductName = new Label();
            this.txtProductName = new TextBox();
            this.lblUnit = new Label();
            this.txtUnit = new TextBox();
            this.lblPrice = new Label();
            this.numPrice = new NumericUpDown();
            this.lblCategory = new Label();
            this.cmbCategory = new ComboBox();
            this.lblManufacturer = new Label();
            this.cmbManufacturer = new ComboBox();
            this.lblDiscount = new Label();
            this.numDiscount = new NumericUpDown();
            this.lblQuantity = new Label();
            this.numQuantity = new NumericUpDown();
            this.lblDescription = new Label();
            this.txtDescription = new TextBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();

            // Настройка контролов
            int yPos = 20;
            int labelWidth = 150;
            int controlWidth = 300;

            // Article
            this.lblArticle.Location = new Point(20, yPos);
            this.lblArticle.Size = new Size(labelWidth, 20);
            this.lblArticle.Text = "Артикул:";
            this.txtArticle.Location = new Point(180, yPos);
            this.txtArticle.Size = new Size(controlWidth, 23);
 

            // Product Name
            this.lblProductName.Location = new Point(20, yPos);
            this.lblProductName.Size = new Size(labelWidth, 20);
            this.lblProductName.Text = "Название товара:";
            this.txtProductName.Location = new Point(180, yPos);
            this.txtProductName.Size = new Size(controlWidth, 23);
        
            // Unit
            this.lblUnit.Location = new Point(20, yPos);
            this.lblUnit.Size = new Size(labelWidth, 20);
            this.lblUnit.Text = "Единица измерения:";
            this.txtUnit.Location = new Point(180, yPos);
            this.txtUnit.Size = new Size(controlWidth, 23);
       
            // Price
            this.lblPrice.Location = new Point(20, yPos);
            this.lblPrice.Size = new Size(labelWidth, 20);
            this.lblPrice.Text = "Цена:";
            this.numPrice.Location = new Point(180, yPos);
            this.numPrice.Size = new Size(controlWidth, 23);
            this.numPrice.DecimalPlaces = 2;
            this.numPrice.Minimum = 0;
            this.numPrice.Maximum = 1000000;
      ;

            // Category
            this.lblCategory.Location = new Point(20, yPos);
            this.lblCategory.Size = new Size(labelWidth, 20);
            this.lblCategory.Text = "Категория:";
            this.cmbCategory.Location = new Point(180, yPos);
            this.cmbCategory.Size = new Size(controlWidth, 23);
           

            // Manufacturer
            this.lblManufacturer.Location = new Point(20, yPos);
            this.lblManufacturer.Size = new Size(labelWidth, 20);
            this.lblManufacturer.Text = "Производитель:";
            this.cmbManufacturer.Location = new Point(180, yPos);
            this.cmbManufacturer.Size = new Size(controlWidth, 23);
         
            // Discount
            this.lblDiscount.Location = new Point(20, yPos);
            this.lblDiscount.Size = new Size(labelWidth, 20);
            this.lblDiscount.Text = "Скидка (%):";
            this.numDiscount.Location = new Point(180, yPos);
            this.numDiscount.Size = new Size(controlWidth, 23);
            this.numDiscount.Minimum = 0;
            this.numDiscount.Maximum = 100;
         

            // Quantity
            this.lblQuantity.Location = new Point(20, yPos);
            this.lblQuantity.Size = new Size(labelWidth, 20);
            this.lblQuantity.Text = "Количество на складе:";
            this.numQuantity.Location = new Point(180, yPos);
            this.numQuantity.Size = new Size(controlWidth, 23);
            this.numQuantity.Minimum = 0;
            this.numQuantity.Maximum = 10000;
         

            // Description
            this.lblDescription.Location = new Point(20, yPos);
            this.lblDescription.Size = new Size(labelWidth, 20);
            this.lblDescription.Text = "Описание:";
            this.txtDescription.Location = new Point(180, yPos);
            this.txtDescription.Size = new Size(controlWidth, 80);
            this.txtDescription.Multiline = true;
            this.txtDescription.ScrollBars = ScrollBars.Vertical;
        

            // Buttons
            this.btnSave.Text = "Сохранить";
            this.btnSave.Size = new Size(100, 30);
            this.btnSave.Location = new Point(180, yPos);
            this.btnSave.BackColor = Color.FromArgb(0, 250, 154);
            this.btnSave.Click += btnSave_Click;

            this.btnCancel.Text = "Отмена";
            this.btnCancel.Size = new Size(100, 30);
            this.btnCancel.Location = new Point(300, yPos);
            this.btnCancel.BackColor = Color.LightGray;
            this.btnCancel.Click += btnCancel_Click;

            this.Controls.AddRange(new Control[] {
            lblArticle, txtArticle, lblProductName, txtProductName,
            lblUnit, txtUnit, lblPrice, numPrice, lblCategory, cmbCategory,
            lblManufacturer, cmbManufacturer, lblDiscount, numDiscount,
            lblQuantity, numQuantity, lblDescription, txtDescription,
            btnSave, btnCancel
        });
        }

        #endregion
        private Label lblArticle;
        private TextBox txtArticle;
        private Label lblProductName;
        private TextBox txtProductName;
        private Label lblUnit;
        private TextBox txtUnit;
        private Label lblPrice;
        private NumericUpDown numPrice;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Label lblManufacturer;
        private ComboBox cmbManufacturer;
        private Label lblDiscount;
        private NumericUpDown numDiscount;
        private Label lblQuantity;
        private NumericUpDown numQuantity;
        private Label lblDescription;
        private TextBox txtDescription;
        private Button btnSave;
        private Button btnCancel;
    }
}