namespace E_commerce.Presentation
{
    partial class Form1
    {
        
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
            _mainPanel = new Panel();
            button1 = new Button();
            _dashboardTitleLabel = new Label();
            _categoryManagementPanel = new Panel();
            _deleteCategoryButton = new Button();
            _categoryManagementLabel = new Label();
            _categoryNameTextBox = new TextBox();
            _addCategoryButton = new Button();
            _editCategoryButton = new Button();
            _categoriesListBox = new ListBox();
            _orderTrackingPanel = new Panel();
            loadOrder = new Button();
            _orderTrackingLabel = new Label();
            _orderSearchTextBox = new TextBox();
            _searchOrderButton = new Button();
            _updateStatusButton = new Button();
            _ordersListBox = new ListBox();
            _productManagementPanel = new Panel();
            _productManagementLabel = new Label();
            _productSearchTextBox = new TextBox();
            _productsDataGridView = new DataGridView();
            _addProductButton = new Button();
            _editProductButton = new Button();
            _deleteProductButton = new Button();
            _productPictureBox = new PictureBox();
             button3 = new Button();
            _mainPanel.SuspendLayout();
            _categoryManagementPanel.SuspendLayout();
            _orderTrackingPanel.SuspendLayout();
            _productManagementPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_productsDataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_productPictureBox).BeginInit();
            SuspendLayout();
            // 
            // _mainPanel
            // 
            _mainPanel.BackColor = Color.Transparent;
            _mainPanel.BorderStyle = BorderStyle.Fixed3D;
            _mainPanel.Controls.Add(button1);
            _mainPanel.Controls.Add(_dashboardTitleLabel);
            _mainPanel.Controls.Add(_categoryManagementPanel);
            _mainPanel.Controls.Add(_orderTrackingPanel);
            _mainPanel.Controls.Add(_productManagementPanel);
            _mainPanel.Controls.Add(_productPictureBox);
            _mainPanel.Location = new Point(11, 13);
            _mainPanel.Margin = new Padding(3, 4, 3, 4);
            _mainPanel.Name = "_mainPanel";
            _mainPanel.Size = new Size(975, 773);
            _mainPanel.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.LightCoral;
            button1.Location = new Point(859, 22);
            button1.Name = "button1";
            button1.Size = new Size(94, 34);
            button1.TabIndex = 6;
            button1.Text = "LogOut";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // _dashboardTitleLabel
            // 
            _dashboardTitleLabel.BackColor = Color.Transparent;
            _dashboardTitleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            _dashboardTitleLabel.ForeColor = Color.White;
            _dashboardTitleLabel.Location = new Point(23, 20);
            _dashboardTitleLabel.Name = "_dashboardTitleLabel";
            _dashboardTitleLabel.Size = new Size(846, 40);
            _dashboardTitleLabel.TabIndex = 0;
            _dashboardTitleLabel.Text = "Administrator Dashboard";
            _dashboardTitleLabel.TextAlign = ContentAlignment.TopCenter;
            // 
            // _categoryManagementPanel
            // 
            _categoryManagementPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _categoryManagementPanel.Controls.Add(_deleteCategoryButton);
            _categoryManagementPanel.Controls.Add(_categoryManagementLabel);
            _categoryManagementPanel.Controls.Add(_categoryNameTextBox);
            _categoryManagementPanel.Controls.Add(_addCategoryButton);
            _categoryManagementPanel.Controls.Add(_editCategoryButton);
            _categoryManagementPanel.Controls.Add(_categoriesListBox);
            _categoryManagementPanel.Location = new Point(23, 80);
            _categoryManagementPanel.Margin = new Padding(3, 4, 3, 4);
            _categoryManagementPanel.Name = "_categoryManagementPanel";
            _categoryManagementPanel.Size = new Size(731, 244);
            _categoryManagementPanel.TabIndex = 1;
            // 
            // _deleteCategoryButton
            // 
            _deleteCategoryButton.BackColor = Color.LightCoral;
            _deleteCategoryButton.Location = new Point(613, 36);
            _deleteCategoryButton.Name = "_deleteCategoryButton";
            _deleteCategoryButton.Size = new Size(94, 34);
            _deleteCategoryButton.TabIndex = 5;
            _deleteCategoryButton.Text = "Delete";
            _deleteCategoryButton.UseVisualStyleBackColor = false;
            _deleteCategoryButton.Click += _deleteCategoryButton_Click;
            // 
            // _categoryManagementLabel
            // 
            _categoryManagementLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            _categoryManagementLabel.ForeColor = Color.White;
            _categoryManagementLabel.Location = new Point(0, 0);
            _categoryManagementLabel.Name = "_categoryManagementLabel";
            _categoryManagementLabel.Size = new Size(229, 33);
            _categoryManagementLabel.TabIndex = 1;
            _categoryManagementLabel.Text = "Category Management";
            // 
            // _categoryNameTextBox
            // 
            _categoryNameTextBox.BorderStyle = BorderStyle.FixedSingle;
            _categoryNameTextBox.Font = new Font("Segoe UI", 10F);
            _categoryNameTextBox.Location = new Point(0, 40);
            _categoryNameTextBox.Margin = new Padding(3, 4, 3, 4);
            _categoryNameTextBox.Name = "_categoryNameTextBox";
            _categoryNameTextBox.Size = new Size(367, 30);
            _categoryNameTextBox.TabIndex = 1;
            // 
            // _addCategoryButton
            // 
            _addCategoryButton.BackColor = Color.LightBlue;
            _addCategoryButton.FlatAppearance.BorderSize = 0;
            _addCategoryButton.FlatStyle = FlatStyle.Flat;
            _addCategoryButton.Location = new Point(387, 37);
            _addCategoryButton.Margin = new Padding(3, 4, 3, 4);
            _addCategoryButton.Name = "_addCategoryButton";
            _addCategoryButton.Size = new Size(91, 33);
            _addCategoryButton.TabIndex = 2;
            _addCategoryButton.Text = "+ Add";
            _addCategoryButton.UseVisualStyleBackColor = false;
            _addCategoryButton.Click += _addCategoryButton_Click;
            // 
            // _editCategoryButton
            // 
            _editCategoryButton.BackColor = Color.LightGray;
            _editCategoryButton.FlatAppearance.BorderSize = 0;
            _editCategoryButton.FlatStyle = FlatStyle.Flat;
            _editCategoryButton.Location = new Point(506, 38);
            _editCategoryButton.Margin = new Padding(3, 4, 3, 4);
            _editCategoryButton.Name = "_editCategoryButton";
            _editCategoryButton.Size = new Size(91, 33);
            _editCategoryButton.TabIndex = 3;
            _editCategoryButton.Text = "Edit";
            _editCategoryButton.UseVisualStyleBackColor = false;
            _editCategoryButton.Click += _editCategoryButton_Click;
            // 
            // _categoriesListBox
            // 
            _categoriesListBox.BorderStyle = BorderStyle.None;
            _categoriesListBox.Font = new Font("Segoe UI", 10F);
            _categoriesListBox.ItemHeight = 23;
            _categoriesListBox.Location = new Point(0, 87);
            _categoriesListBox.Margin = new Padding(3, 4, 3, 4);
            _categoriesListBox.Name = "_categoriesListBox";
            _categoriesListBox.Size = new Size(707, 115);
            _categoriesListBox.TabIndex = 4;
            // 
            // _orderTrackingPanel
            // 
            _orderTrackingPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _orderTrackingPanel.Controls.Add(loadOrder);
            _orderTrackingPanel.Controls.Add(_orderTrackingLabel);
            _orderTrackingPanel.Controls.Add(_orderSearchTextBox);
            _orderTrackingPanel.Controls.Add(_searchOrderButton);
            _orderTrackingPanel.Controls.Add(_updateStatusButton);
            _orderTrackingPanel.Controls.Add(_ordersListBox);
            _orderTrackingPanel.Location = new Point(23, 573);
            _orderTrackingPanel.Margin = new Padding(3, 4, 3, 4);
            _orderTrackingPanel.Name = "_orderTrackingPanel";
            _orderTrackingPanel.Size = new Size(930, 187);
            _orderTrackingPanel.TabIndex = 3;
            // 
            // loadOrder
            // 
            loadOrder.BackColor = Color.LightSteelBlue;
            loadOrder.FlatAppearance.BorderSize = 0;
            loadOrder.FlatStyle = FlatStyle.Flat;
            loadOrder.Location = new Point(594, 38);
            loadOrder.Margin = new Padding(3, 4, 3, 4);
            loadOrder.Name = "loadOrder";
            loadOrder.Size = new Size(137, 33);
            loadOrder.TabIndex = 5;
            loadOrder.Text = "Load";
            loadOrder.UseVisualStyleBackColor = false;
            loadOrder.Click += loadOrder_Click;
            // 
            // _orderTrackingLabel
            // 
            _orderTrackingLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            _orderTrackingLabel.ForeColor = Color.White;
            _orderTrackingLabel.Location = new Point(0, 0);
            _orderTrackingLabel.Name = "_orderTrackingLabel";
            _orderTrackingLabel.Size = new Size(229, 33);
            _orderTrackingLabel.TabIndex = 0;
            _orderTrackingLabel.Text = "Order Tracking";
            // 
            // _orderSearchTextBox
            // 
            _orderSearchTextBox.BorderStyle = BorderStyle.FixedSingle;
            _orderSearchTextBox.Font = new Font("Segoe UI", 10F);
            _orderSearchTextBox.Location = new Point(0, 40);
            _orderSearchTextBox.Margin = new Padding(3, 4, 3, 4);
            _orderSearchTextBox.Name = "_orderSearchTextBox";
            _orderSearchTextBox.PlaceholderText = "Search Order ID...";
            _orderSearchTextBox.Size = new Size(285, 30);
            _orderSearchTextBox.TabIndex = 1;
            // 
            // _searchOrderButton
            // 
            _searchOrderButton.BackColor = Color.LightGray;
            _searchOrderButton.FlatAppearance.BorderSize = 0;
            _searchOrderButton.FlatStyle = FlatStyle.Flat;
            _searchOrderButton.Location = new Point(297, 40);
            _searchOrderButton.Margin = new Padding(3, 4, 3, 4);
            _searchOrderButton.Name = "_searchOrderButton";
            _searchOrderButton.Size = new Size(137, 33);
            _searchOrderButton.TabIndex = 2;
            _searchOrderButton.Text = "Search Order";
            _searchOrderButton.UseVisualStyleBackColor = false;
            _searchOrderButton.Click += _searchOrderButton_Click;
            // 
            // _updateStatusButton
            // 
            _updateStatusButton.BackColor = Color.LightGreen;
            _updateStatusButton.FlatAppearance.BorderSize = 0;
            _updateStatusButton.FlatStyle = FlatStyle.Flat;
            _updateStatusButton.Location = new Point(446, 40);
            _updateStatusButton.Margin = new Padding(3, 4, 3, 4);
            _updateStatusButton.Name = "_updateStatusButton";
            _updateStatusButton.Size = new Size(137, 33);
            _updateStatusButton.TabIndex = 3;
            _updateStatusButton.Text = "Update Status";
            _updateStatusButton.UseVisualStyleBackColor = false;
            _updateStatusButton.Click += _updateStatusButton_Click;
            // 
            // _ordersListBox
            // 
            _ordersListBox.BorderStyle = BorderStyle.None;
            _ordersListBox.Font = new Font("Segoe UI", 10F);
            _ordersListBox.ItemHeight = 23;
            _ordersListBox.Location = new Point(0, 87);
            _ordersListBox.Margin = new Padding(3, 4, 3, 4);
            _ordersListBox.Name = "_ordersListBox";
            _ordersListBox.Size = new Size(821, 92);
            _ordersListBox.TabIndex = 4;
            // 
            // _productManagementPanel
            // 
            _productManagementPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _productManagementPanel.Controls.Add(button3);
            _productManagementPanel.Controls.Add(_productManagementLabel);
            _productManagementPanel.Controls.Add(_productSearchTextBox);
            _productManagementPanel.Controls.Add(_productsDataGridView);
            _productManagementPanel.Controls.Add(_addProductButton);
            _productManagementPanel.Controls.Add(_editProductButton);
            _productManagementPanel.Controls.Add(_deleteProductButton);
            _productManagementPanel.Location = new Point(23, 328);
            _productManagementPanel.Margin = new Padding(3, 4, 3, 4);
            _productManagementPanel.Name = "_productManagementPanel";
            _productManagementPanel.Size = new Size(930, 240);
            _productManagementPanel.TabIndex = 2;
            // 
            // _productManagementLabel
            // 
            _productManagementLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            _productManagementLabel.ForeColor = Color.White;
            _productManagementLabel.Location = new Point(0, 0);
            _productManagementLabel.Name = "_productManagementLabel";
            _productManagementLabel.Size = new Size(229, 33);
            _productManagementLabel.TabIndex = 2;
            _productManagementLabel.Text = "Product Management";
            // 
            // _productSearchTextBox
            // 
            _productSearchTextBox.BorderStyle = BorderStyle.FixedSingle;
            _productSearchTextBox.Font = new Font("Segoe UI", 10F);
            _productSearchTextBox.Location = new Point(0, 34);
            _productSearchTextBox.Margin = new Padding(3, 4, 3, 4);
            _productSearchTextBox.Name = "_productSearchTextBox";
            _productSearchTextBox.PlaceholderText = "Search products...";
            _productSearchTextBox.Size = new Size(707, 30);
            _productSearchTextBox.TabIndex = 1;
            _productSearchTextBox.TextChanged += _productSearchTextBox_TextChanged;
            // 
            // _productsDataGridView
            // 
            _productsDataGridView.AllowUserToAddRows = false;
            _productsDataGridView.AllowUserToDeleteRows = false;
            _productsDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _productsDataGridView.Font = new Font("Segoe UI", 9F);
            _productsDataGridView.Location = new Point(0, 74);
            _productsDataGridView.Margin = new Padding(3, 4, 3, 4);
            _productsDataGridView.Name = "_productsDataGridView";
            _productsDataGridView.ReadOnly = true;
            _productsDataGridView.RowHeadersVisible = false;
            _productsDataGridView.RowHeadersWidth = 51;
            _productsDataGridView.Size = new Size(775, 162);
            _productsDataGridView.TabIndex = 2;
            // 
            // _addProductButton
            // 
            _addProductButton.BackColor = Color.LightBlue;
            _addProductButton.FlatAppearance.BorderSize = 0;
            _addProductButton.FlatStyle = FlatStyle.Flat;
            _addProductButton.Location = new Point(813, 92);
            _addProductButton.Margin = new Padding(3, 4, 3, 4);
            _addProductButton.Name = "_addProductButton";
            _addProductButton.Size = new Size(91, 33);
            _addProductButton.TabIndex = 3;
            _addProductButton.Text = "+ Add";
            _addProductButton.UseVisualStyleBackColor = false;
            _addProductButton.Click += _addProductButton_Click;
            // 
            // _editProductButton
            // 
            _editProductButton.BackColor = Color.LightGray;
            _editProductButton.FlatAppearance.BorderSize = 0;
            _editProductButton.FlatStyle = FlatStyle.Flat;
            _editProductButton.Location = new Point(813, 133);
            _editProductButton.Margin = new Padding(3, 4, 3, 4);
            _editProductButton.Name = "_editProductButton";
            _editProductButton.Size = new Size(91, 33);
            _editProductButton.TabIndex = 4;
            _editProductButton.Text = "Edit";
            _editProductButton.UseVisualStyleBackColor = false;
            _editProductButton.Click += _editProductButton_Click;
            // 
            // _deleteProductButton
            // 
            _deleteProductButton.BackColor = Color.LightCoral;
            _deleteProductButton.FlatAppearance.BorderSize = 0;
            _deleteProductButton.FlatStyle = FlatStyle.Flat;
            _deleteProductButton.Location = new Point(813, 174);
            _deleteProductButton.Margin = new Padding(3, 4, 3, 4);
            _deleteProductButton.Name = "_deleteProductButton";
            _deleteProductButton.Size = new Size(91, 33);
            _deleteProductButton.TabIndex = 5;
            _deleteProductButton.Text = "Delete";
            _deleteProductButton.UseVisualStyleBackColor = false;
            _deleteProductButton.Click += _deleteProductButton_Click;
            // 
            // _productPictureBox
            // 
            _productPictureBox.BackColor = Color.Transparent;
            _productPictureBox.Location = new Point(760, 80);
            _productPictureBox.Name = "_productPictureBox";
            _productPictureBox.Size = new Size(193, 241);
            _productPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            _productPictureBox.TabIndex = 5;
            _productPictureBox.TabStop = false;
            // 
            // button3
            // 
            button3.Location = new Point(737, 34);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 6;
            button3.Text = "Refresh";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gainsboro;
            ClientSize = new Size(998, 800);
            Controls.Add(_mainPanel);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Administrator Dashboard";
            _mainPanel.ResumeLayout(false);
            _categoryManagementPanel.ResumeLayout(false);
            _categoryManagementPanel.PerformLayout();
            _orderTrackingPanel.ResumeLayout(false);
            _orderTrackingPanel.PerformLayout();
            _productManagementPanel.ResumeLayout(false);
            _productManagementPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)_productsDataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)_productPictureBox).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.PictureBox _productPictureBox;
        private System.Windows.Forms.Panel _mainPanel;
        private System.Windows.Forms.Label _dashboardTitleLabel;

        // Category Management
        private System.Windows.Forms.Panel _categoryManagementPanel;
        private System.Windows.Forms.Label _categoryManagementLabel;
        private System.Windows.Forms.TextBox _categoryNameTextBox;
        private System.Windows.Forms.Button _addCategoryButton;
        private System.Windows.Forms.Button _editCategoryButton;
        private System.Windows.Forms.ListBox _categoriesListBox;

        // Product Management
        private System.Windows.Forms.Panel _productManagementPanel;
        private System.Windows.Forms.Label _productManagementLabel;
        private System.Windows.Forms.TextBox _productSearchTextBox;
        private System.Windows.Forms.DataGridView _productsDataGridView;
        private System.Windows.Forms.Button _addProductButton;
        private System.Windows.Forms.Button _editProductButton;
        private System.Windows.Forms.Button _deleteProductButton;

        // Order Tracking
        private System.Windows.Forms.Panel _orderTrackingPanel;
        private System.Windows.Forms.Label _orderTrackingLabel;
        private System.Windows.Forms.TextBox _orderSearchTextBox;
        private System.Windows.Forms.Button _searchOrderButton;
        private System.Windows.Forms.Button _updateStatusButton;
        private System.Windows.Forms.ListBox _ordersListBox;
        private Button _deleteCategoryButton;
        private Button loadOrder;
        private Button button1;
        //private Button button2;
        private Button button3;
    }
}