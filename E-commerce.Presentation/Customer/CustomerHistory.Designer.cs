namespace E_commerce.Presentation.Customer
{
    partial class CustomerHistory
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
            dgvOrderHistorySummary = new DataGridView();
            dgvOrderHistoryDetails = new DataGridView();
            ProductName = new DataGridViewTextBoxColumn();
            Quantity = new DataGridViewTextBoxColumn();
            Price = new DataGridViewTextBoxColumn();
            TotalPrice = new DataGridViewTextBoxColumn();
            label2 = new Label();
            label1 = new Label();
            OderNum = new DataGridViewTextBoxColumn();
            Oderdate = new DataGridViewTextBoxColumn();
            TotalAmount = new DataGridViewTextBoxColumn();
            OderStatus = new DataGridViewTextBoxColumn();
            Actions = new DataGridViewButtonColumn();
            OrderId = new DataGridViewTextBoxColumn();
            Cancleorder = new DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)dgvOrderHistorySummary).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderHistoryDetails).BeginInit();
            SuspendLayout();
            // 
            // dgvOrderHistorySummary
            // 
            dgvOrderHistorySummary.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOrderHistorySummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderHistorySummary.BackgroundColor = SystemColors.ButtonHighlight;
            dgvOrderHistorySummary.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderHistorySummary.Columns.AddRange(new DataGridViewColumn[] { OderNum, Oderdate, TotalAmount, OderStatus, Actions, OrderId, Cancleorder });
            dgvOrderHistorySummary.Location = new Point(12, 42);
            dgvOrderHistorySummary.Name = "dgvOrderHistorySummary";
            dgvOrderHistorySummary.Size = new Size(595, 435);
            dgvOrderHistorySummary.TabIndex = 0;
            dgvOrderHistorySummary.CellContentClick += dgvOrderHistorySummary_CellContentClick_1;
            // 
            // dgvOrderHistoryDetails
            // 
            dgvOrderHistoryDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            dgvOrderHistoryDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderHistoryDetails.BackgroundColor = SystemColors.ControlLightLight;
            dgvOrderHistoryDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderHistoryDetails.Columns.AddRange(new DataGridViewColumn[] { ProductName, Quantity, Price, TotalPrice });
            dgvOrderHistoryDetails.Location = new Point(634, 42);
            dgvOrderHistoryDetails.Name = "dgvOrderHistoryDetails";
            dgvOrderHistoryDetails.Size = new Size(580, 435);
            dgvOrderHistoryDetails.TabIndex = 0;
            // 
            // ProductName
            // 
            ProductName.HeaderText = "Product Name";
            ProductName.Name = "ProductName";
            ProductName.ReadOnly = true;
            // 
            // Quantity
            // 
            Quantity.HeaderText = "Quantity";
            Quantity.Name = "Quantity";
            Quantity.ReadOnly = true;
            // 
            // Price
            // 
            Price.HeaderText = "Price";
            Price.Name = "Price";
            Price.ReadOnly = true;
            // 
            // TotalPrice
            // 
            TotalPrice.HeaderText = "TotalPrice";
            TotalPrice.Name = "TotalPrice";
            TotalPrice.ReadOnly = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(16, 10);
            label2.Name = "label2";
            label2.Size = new Size(92, 19);
            label2.TabIndex = 1;
            label2.Text = "Oder History";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(640, 9);
            label1.Name = "label1";
            label1.Size = new Size(90, 19);
            label1.TabIndex = 1;
            label1.Text = "Oder Details";
            // 
            // OderNum
            // 
            OderNum.HeaderText = "Order Number";
            OderNum.Name = "OderNum";
            OderNum.ReadOnly = true;
            // 
            // Oderdate
            // 
            Oderdate.HeaderText = "Order Date";
            Oderdate.Name = "Oderdate";
            Oderdate.ReadOnly = true;
            // 
            // TotalAmount
            // 
            TotalAmount.HeaderText = "Total Amount";
            TotalAmount.Name = "TotalAmount";
            TotalAmount.ReadOnly = true;
            // 
            // OderStatus
            // 
            OderStatus.HeaderText = "Oder Status";
            OderStatus.Name = "OderStatus";
            OderStatus.ReadOnly = true;
            // 
            // Actions
            // 
            Actions.HeaderText = "Actions";
            Actions.Name = "Actions";
            Actions.Text = "View Details";
            Actions.UseColumnTextForButtonValue = true;
            // 
            // OrderId
            // 
            OrderId.HeaderText = "Order Id";
            OrderId.Name = "OrderId";
            OrderId.ReadOnly = true;
            OrderId.Visible = false;
            // 
            // Cancleorder
            // 
            Cancleorder.HeaderText = "Cancle";
            Cancleorder.Name = "Cancleorder";
            Cancleorder.Text = "Cancle";
            Cancleorder.UseColumnTextForButtonValue = true;
            // 
            // CustomerHistory
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1231, 489);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(dgvOrderHistoryDetails);
            Controls.Add(dgvOrderHistorySummary);
            FormBorderStyle = FormBorderStyle.None;
            Name = "CustomerHistory";
            Text = "CustomerHistory";
            ((System.ComponentModel.ISupportInitialize)dgvOrderHistorySummary).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderHistoryDetails).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvOrderHistorySummary;
        private DataGridView dgvOrderHistoryDetails;
        private DataGridViewTextBoxColumn ProductName;
        private DataGridViewTextBoxColumn Quantity;
        private DataGridViewTextBoxColumn Price;
        private DataGridViewTextBoxColumn TotalPrice;
        private Label label2;
        private Label label1;
        private DataGridViewTextBoxColumn OderNum;
        private DataGridViewTextBoxColumn Oderdate;
        private DataGridViewTextBoxColumn TotalAmount;
        private DataGridViewTextBoxColumn OderStatus;
        private DataGridViewButtonColumn Actions;
        private DataGridViewTextBoxColumn OrderId;
        private DataGridViewButtonColumn Cancleorder;
    }
}