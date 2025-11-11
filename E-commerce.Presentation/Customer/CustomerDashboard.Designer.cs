namespace E_commerce.Presentation.Customer
{
    partial class CustomerDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerDashboard));
            panel1 = new Panel();
            welcomlable = new Label();
            logoutPanel = new Panel();
            pictureBox4 = new PictureBox();
            label4 = new Label();
            OrderHistoryPanel = new Panel();
            label3 = new Label();
            pictureBox3 = new PictureBox();
            CartPanel = new Panel();
            pictureBox2 = new PictureBox();
            label2 = new Label();
            productpanel = new Panel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            homepanel = new Panel();
            panel1.SuspendLayout();
            logoutPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            OrderHistoryPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            CartPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            productpanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(45, 45, 48);
            panel1.Controls.Add(welcomlable);
            panel1.Controls.Add(logoutPanel);
            panel1.Controls.Add(OrderHistoryPanel);
            panel1.Controls.Add(CartPanel);
            panel1.Controls.Add(productpanel);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1247, 66);
            panel1.TabIndex = 0;
            // 
            // welcomlable
            // 
            welcomlable.AutoSize = true;
            welcomlable.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            welcomlable.ForeColor = Color.White;
            welcomlable.Location = new Point(37, 18);
            welcomlable.Name = "welcomlable";
            welcomlable.Size = new Size(0, 24);
            welcomlable.TabIndex = 2;
            // 
            // logoutPanel
            // 
            logoutPanel.BackColor = Color.Teal;
            logoutPanel.Controls.Add(pictureBox4);
            logoutPanel.Controls.Add(label4);
            logoutPanel.Location = new Point(1055, 10);
            logoutPanel.Name = "logoutPanel";
            logoutPanel.Size = new Size(158, 48);
            logoutPanel.TabIndex = 1;
            logoutPanel.Click += logoutPanel_Click;
            logoutPanel.ForeColor = Color.Transparent;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(14, 7);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(32, 32);
            pictureBox4.TabIndex = 1;
            pictureBox4.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(70, 12);
            label4.Name = "label4";
            label4.Size = new Size(68, 22);
            label4.TabIndex = 0;
            label4.Text = "Logout";
            // 
            // OrderHistoryPanel
            // 
            OrderHistoryPanel.BackColor = Color.Teal;
            OrderHistoryPanel.Controls.Add(label3);
            OrderHistoryPanel.Controls.Add(pictureBox3);
            OrderHistoryPanel.Location = new Point(789, 10);
            OrderHistoryPanel.Name = "OrderHistoryPanel";
            OrderHistoryPanel.Size = new Size(158, 48);
            OrderHistoryPanel.TabIndex = 1;
            OrderHistoryPanel.Click += OrderHistoryPanel_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(77, 5);
            label3.Name = "label3";
            label3.Size = new Size(59, 38);
            label3.TabIndex = 0;
            label3.Text = "Order \r\nHistory";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(9, 7);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(32, 32);
            pictureBox3.TabIndex = 1;
            pictureBox3.TabStop = false;
            // 
            // CartPanel
            // 
            CartPanel.BackColor = Color.Teal;
            CartPanel.Controls.Add(pictureBox2);
            CartPanel.Controls.Add(label2);
            CartPanel.Location = new Point(536, 10);
            CartPanel.Name = "CartPanel";
            CartPanel.Size = new Size(158, 48);
            CartPanel.TabIndex = 1;
            CartPanel.Click += CartPanel_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(9, 7);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(32, 32);
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(79, 13);
            label2.Name = "label2";
            label2.Size = new Size(48, 22);
            label2.TabIndex = 0;
            label2.Text = "Cart";
            // 
            // productpanel
            // 
            productpanel.BackColor = Color.Teal;
            productpanel.Controls.Add(pictureBox1);
            productpanel.Controls.Add(label1);
            productpanel.Location = new Point(282, 10);
            productpanel.Name = "productpanel";
            productpanel.Size = new Size(158, 48);
            productpanel.TabIndex = 1;
            productpanel.Click += productpanel_Click;
            productpanel.ForeColor = Color.Transparent;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(9, 7);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(32, 32);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(59, 11);
            label1.Name = "label1";
            label1.Size = new Size(83, 22);
            label1.TabIndex = 0;
            label1.Text = "Products";
            // 
            // homepanel
            // 
            homepanel.BackColor = Color.White;
            homepanel.Dock = DockStyle.Fill;
            homepanel.Location = new Point(0, 66);
            homepanel.Name = "homepanel";
            homepanel.Size = new Size(1247, 536);
            homepanel.TabIndex = 1;
            // 
            // CustomerDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1247, 602);
            Controls.Add(homepanel);
            Controls.Add(panel1);
            Name = "CustomerDashboard";
            Text = "CustomerDashboard";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            logoutPanel.ResumeLayout(false);
            logoutPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            OrderHistoryPanel.ResumeLayout(false);
            OrderHistoryPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            CartPanel.ResumeLayout(false);
            CartPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            productpanel.ResumeLayout(false);
            productpanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel1;
        private Panel homepanel;
        private Panel productpanel;
        private PictureBox pictureBox1;
        private Label label1;
        private Panel logoutPanel;
        private PictureBox pictureBox4;
        private Label label4;
        private Panel OrderHistoryPanel;
        private PictureBox pictureBox3;
        private Label label3;
        private Panel CartPanel;
        private PictureBox pictureBox2;
        private Label label2;
        private Label welcomlable;
    }
}