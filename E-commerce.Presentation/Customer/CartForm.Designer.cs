namespace E_commerce.Presentation.Customer
{
    partial class CartForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            dataGridView1 = new DataGridView();
            ProductNumber = new DataGridViewTextBoxColumn();
            ProductName = new DataGridViewTextBoxColumn();
            ProductCategory = new DataGridViewTextBoxColumn();
            ProductQuantity = new DataGridViewTextBoxColumn();
            UnitPrice = new DataGridViewTextBoxColumn();
            addQuantity = new DataGridViewButtonColumn();
            removeQuantity = new DataGridViewButtonColumn();
            DeleteProduct = new DataGridViewButtonColumn();
            groupBox1 = new GroupBox();
            PlaceOrderbtn = new Button();
            Customernamelbl = new Label();
            TotalAmountlbl = new Label();
            productsnumberlbl = new Label();
            label2 = new Label();
            label4 = new Label();
            label3 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ProductNumber, ProductName, ProductCategory, ProductQuantity, UnitPrice, addQuantity, removeQuantity, DeleteProduct });
            dataGridView1.Location = new Point(13, 31);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(843, 417);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // ProductNumber
            // 
            ProductNumber.HeaderText = "Product Numbet";
            ProductNumber.Name = "ProductNumber";
            ProductNumber.ReadOnly = true;
            // 
            // ProductName
            // 
            ProductName.HeaderText = "Product Name";
            ProductName.Name = "ProductName";
            ProductName.ReadOnly = true;
            // 
            // ProductCategory
            // 
            ProductCategory.HeaderText = "Product Category";
            ProductCategory.Name = "ProductCategory";
            ProductCategory.ReadOnly = true;
            // 
            // ProductQuantity
            // 
            ProductQuantity.HeaderText = "Quantity";
            ProductQuantity.Name = "ProductQuantity";
            ProductQuantity.ReadOnly = true;
            // 
            // UnitPrice
            // 
            UnitPrice.HeaderText = "Unit Price";
            UnitPrice.Name = "UnitPrice";
            UnitPrice.ReadOnly = true;
            // 
            // addQuantity
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addQuantity.DefaultCellStyle = dataGridViewCellStyle1;
            addQuantity.HeaderText = "Actions";
            addQuantity.Name = "addQuantity";
            addQuantity.Text = "+";
            addQuantity.UseColumnTextForButtonValue = true;
            // 
            // removeQuantity
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            removeQuantity.DefaultCellStyle = dataGridViewCellStyle2;
            removeQuantity.HeaderText = "Actions";
            removeQuantity.Name = "removeQuantity";
            removeQuantity.Text = "-";
            removeQuantity.UseColumnTextForButtonValue = true;
            // 
            // DeleteProduct
            // 
            DeleteProduct.HeaderText = "remove";
            DeleteProduct.Name = "DeleteProduct";
            DeleteProduct.Text = "Delete";
            DeleteProduct.UseColumnTextForButtonValue = true;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(PlaceOrderbtn);
            groupBox1.Controls.Add(Customernamelbl);
            groupBox1.Controls.Add(TotalAmountlbl);
            groupBox1.Controls.Add(productsnumberlbl);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(883, 61);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(320, 333);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Oder Details";
            // 
            // PlaceOrderbtn
            // 
            PlaceOrderbtn.Anchor = AnchorStyles.None;
            PlaceOrderbtn.Font = new Font("Times New Roman", 11.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            PlaceOrderbtn.Location = new Point(85, 281);
            PlaceOrderbtn.Name = "PlaceOrderbtn";
            PlaceOrderbtn.Size = new Size(128, 23);
            PlaceOrderbtn.TabIndex = 2;
            PlaceOrderbtn.Text = "Place Order";
            PlaceOrderbtn.UseVisualStyleBackColor = true;
            PlaceOrderbtn.Click += PlaceOrderbtn_Click;
            // 
            // Customernamelbl
            // 
            Customernamelbl.Anchor = AnchorStyles.None;
            Customernamelbl.AutoSize = true;
            Customernamelbl.Font = new Font("Times New Roman", 12F, FontStyle.Italic);
            Customernamelbl.Location = new Point(168, 221);
            Customernamelbl.Name = "Customernamelbl";
            Customernamelbl.Size = new Size(45, 19);
            Customernamelbl.TabIndex = 1;
            Customernamelbl.Text = "label2";
            // 
            // TotalAmountlbl
            // 
            TotalAmountlbl.Anchor = AnchorStyles.None;
            TotalAmountlbl.AutoSize = true;
            TotalAmountlbl.Font = new Font("Times New Roman", 12F, FontStyle.Italic);
            TotalAmountlbl.Location = new Point(133, 158);
            TotalAmountlbl.Name = "TotalAmountlbl";
            TotalAmountlbl.Size = new Size(45, 19);
            TotalAmountlbl.TabIndex = 1;
            TotalAmountlbl.Text = "label2";
            // 
            // productsnumberlbl
            // 
            productsnumberlbl.Anchor = AnchorStyles.None;
            productsnumberlbl.AutoSize = true;
            productsnumberlbl.Font = new Font("Times New Roman", 12F, FontStyle.Italic);
            productsnumberlbl.Location = new Point(168, 94);
            productsnumberlbl.Name = "productsnumberlbl";
            productsnumberlbl.Size = new Size(45, 19);
            productsnumberlbl.TabIndex = 1;
            productsnumberlbl.Text = "label2";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(101, 36);
            label2.Name = "label2";
            label2.Size = new Size(98, 24);
            label2.TabIndex = 0;
            label2.Text = "Order Bill";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.None;
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Italic);
            label4.Location = new Point(23, 221);
            label4.Name = "label4";
            label4.Size = new Size(116, 19);
            label4.TabIndex = 0;
            label4.Text = "Customer Name :";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Italic);
            label3.Location = new Point(23, 158);
            label3.Name = "label3";
            label3.Size = new Size(79, 19);
            label3.TabIndex = 0;
            label3.Text = "Total Cost :";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Italic);
            label1.Location = new Point(23, 94);
            label1.Name = "label1";
            label1.Size = new Size(124, 19);
            label1.TabIndex = 0;
            label1.Text = "Products Number :";
            // 
            // CartForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1231, 489);
            Controls.Add(groupBox1);
            Controls.Add(dataGridView1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "CartForm";
            Text = "Cart";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private GroupBox groupBox1;
        private DataGridViewTextBoxColumn ProductNumber;
        private DataGridViewTextBoxColumn ProductName;
        private DataGridViewTextBoxColumn ProductCategory;
        private DataGridViewTextBoxColumn ProductQuantity;
        private DataGridViewTextBoxColumn UnitPrice;
        private DataGridViewButtonColumn addQuantity;
        private DataGridViewButtonColumn removeQuantity;
        private DataGridViewButtonColumn DeleteProduct;
        private Label productsnumberlbl;
        private Label label1;
        private Label TotalAmountlbl;
        private Label label2;
        private Label label3;
        private Button PlaceOrderbtn;
        private Label Customernamelbl;
        private Label label4;
    }
}