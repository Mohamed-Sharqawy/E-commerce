namespace E_commerce.Presentation.Customer
{
    partial class ProductsForm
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
            panel1 = new Panel();
            ProductDescriptiontext = new Label();
            pricelblvalue = new Label();
            productnamelblvalue = new Label();
            Stocklblvalue = new Label();
            Descriptionlbl = new Label();
            Stocklbl = new Label();
            categorylblvalue = new Label();
            categorylbl = new Label();
            Pricelbl = new Label();
            Productnamelbl = new Label();
            pictureBoxDetails = new PictureBox();
            panel2 = new Panel();
            Searchtext = new TextBox();
            Searchbtn = new Button();
            panelProductCatalog = new FlowLayoutPanel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxDetails).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(ProductDescriptiontext);
            panel1.Controls.Add(pricelblvalue);
            panel1.Controls.Add(productnamelblvalue);
            panel1.Controls.Add(Stocklblvalue);
            panel1.Controls.Add(Descriptionlbl);
            panel1.Controls.Add(Stocklbl);
            panel1.Controls.Add(categorylblvalue);
            panel1.Controls.Add(categorylbl);
            panel1.Controls.Add(Pricelbl);
            panel1.Controls.Add(Productnamelbl);
            panel1.Controls.Add(pictureBoxDetails);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(742, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(489, 489);
            panel1.TabIndex = 2;
            // 
            // ProductDescriptiontext
            // 
            ProductDescriptiontext.Location = new Point(16, 361);
            ProductDescriptiontext.Margin = new Padding(4, 0, 4, 0);
            ProductDescriptiontext.Name = "ProductDescriptiontext";
            ProductDescriptiontext.Size = new Size(439, 109);
            ProductDescriptiontext.TabIndex = 7;
            ProductDescriptiontext.Text = "Product description goes here...";
            // 
            // pricelblvalue
            // 
            pricelblvalue.AutoSize = true;
            pricelblvalue.Font = new Font("Times New Roman", 14.25F, FontStyle.Italic);
            pricelblvalue.Location = new Point(169, 226);
            pricelblvalue.Margin = new Padding(4, 0, 4, 0);
            pricelblvalue.Name = "pricelblvalue";
            pricelblvalue.Size = new Size(60, 21);
            pricelblvalue.TabIndex = 6;
            pricelblvalue.Text = "$00.00";
            // 
            // productnamelblvalue
            // 
            productnamelblvalue.AutoSize = true;
            productnamelblvalue.Font = new Font("Times New Roman", 14.25F, FontStyle.Italic);
            productnamelblvalue.Location = new Point(169, 189);
            productnamelblvalue.Margin = new Padding(4, 0, 4, 0);
            productnamelblvalue.Name = "productnamelblvalue";
            productnamelblvalue.Size = new Size(118, 21);
            productnamelblvalue.TabIndex = 5;
            productnamelblvalue.Text = "Product Name";
            // 
            // Stocklblvalue
            // 
            Stocklblvalue.AutoSize = true;
            Stocklblvalue.Font = new Font("Times New Roman", 14.25F, FontStyle.Italic);
            Stocklblvalue.Location = new Point(169, 301);
            Stocklblvalue.Margin = new Padding(4, 0, 4, 0);
            Stocklblvalue.Name = "Stocklblvalue";
            Stocklblvalue.Size = new Size(19, 21);
            Stocklblvalue.TabIndex = 5;
            Stocklblvalue.Text = "0";
            // 
            // Descriptionlbl
            // 
            Descriptionlbl.AutoSize = true;
            Descriptionlbl.Font = new Font("Times New Roman", 12F, FontStyle.Italic);
            Descriptionlbl.Location = new Point(15, 337);
            Descriptionlbl.Margin = new Padding(4, 0, 4, 0);
            Descriptionlbl.Name = "Descriptionlbl";
            Descriptionlbl.Size = new Size(130, 19);
            Descriptionlbl.TabIndex = 5;
            Descriptionlbl.Text = "Product Description";
            // 
            // Stocklbl
            // 
            Stocklbl.AutoSize = true;
            Stocklbl.Font = new Font("Times New Roman", 12F, FontStyle.Italic);
            Stocklbl.Location = new Point(20, 303);
            Stocklbl.Margin = new Padding(4, 0, 4, 0);
            Stocklbl.Name = "Stocklbl";
            Stocklbl.Size = new Size(56, 19);
            Stocklbl.TabIndex = 5;
            Stocklbl.Text = "Stock  :";
            // 
            // categorylblvalue
            // 
            categorylblvalue.AutoSize = true;
            categorylblvalue.Font = new Font("Times New Roman", 14.25F, FontStyle.Italic);
            categorylblvalue.Location = new Point(169, 262);
            categorylblvalue.Margin = new Padding(4, 0, 4, 0);
            categorylblvalue.Name = "categorylblvalue";
            categorylblvalue.Size = new Size(78, 21);
            categorylblvalue.TabIndex = 5;
            categorylblvalue.Text = "Category";
            // 
            // categorylbl
            // 
            categorylbl.AutoSize = true;
            categorylbl.Font = new Font("Times New Roman", 12F, FontStyle.Italic);
            categorylbl.Location = new Point(20, 264);
            categorylbl.Margin = new Padding(4, 0, 4, 0);
            categorylbl.Name = "categorylbl";
            categorylbl.Size = new Size(72, 19);
            categorylbl.TabIndex = 5;
            categorylbl.Text = "Category :";
            // 
            // Pricelbl
            // 
            Pricelbl.AutoSize = true;
            Pricelbl.Font = new Font("Times New Roman", 12F, FontStyle.Italic);
            Pricelbl.Location = new Point(20, 224);
            Pricelbl.Margin = new Padding(4, 0, 4, 0);
            Pricelbl.Name = "Pricelbl";
            Pricelbl.Size = new Size(47, 19);
            Pricelbl.TabIndex = 5;
            Pricelbl.Text = "Price :";
            // 
            // Productnamelbl
            // 
            Productnamelbl.AutoSize = true;
            Productnamelbl.Font = new Font("Times New Roman", 12F, FontStyle.Italic);
            Productnamelbl.Location = new Point(20, 189);
            Productnamelbl.Margin = new Padding(4, 0, 4, 0);
            Productnamelbl.Name = "Productnamelbl";
            Productnamelbl.Size = new Size(105, 19);
            Productnamelbl.TabIndex = 5;
            Productnamelbl.Text = "Product Name :";
            // 
            // pictureBoxDetails
            // 
            pictureBoxDetails.BorderStyle = BorderStyle.Fixed3D;
            pictureBoxDetails.Location = new Point(9, 10);
            pictureBoxDetails.Margin = new Padding(4, 3, 4, 3);
            pictureBoxDetails.Name = "pictureBoxDetails";
            pictureBoxDetails.Size = new Size(443, 160);
            pictureBoxDetails.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxDetails.TabIndex = 4;
            pictureBoxDetails.TabStop = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(Searchtext);
            panel2.Controls.Add(Searchbtn);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(742, 46);
            panel2.TabIndex = 0;
            // 
            // Searchtext
            // 
            Searchtext.Location = new Point(206, 12);
            Searchtext.Name = "Searchtext";
            Searchtext.Size = new Size(249, 23);
            Searchtext.TabIndex = 1;
            Searchtext.TextChanged += txtSearch_TextChanged;
            // 
            // Searchbtn
            // 
            Searchbtn.BackColor = Color.DarkGray;
            Searchbtn.FlatStyle = FlatStyle.Popup;
            Searchbtn.Font = new Font("Times New Roman", 11.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            Searchbtn.ForeColor = Color.Black;
            Searchbtn.Location = new Point(468, 10);
            Searchbtn.Name = "Searchbtn";
            Searchbtn.Size = new Size(141, 25);
            Searchbtn.TabIndex = 0;
            Searchbtn.Text = "Search";
            Searchbtn.UseVisualStyleBackColor = false;
            Searchbtn.Click += btnSearch_Click;
            // 
            // panelProductCatalog
            // 
            panelProductCatalog.AutoScroll = true;
            panelProductCatalog.Dock = DockStyle.Fill;
            panelProductCatalog.Location = new Point(0, 46);
            panelProductCatalog.Name = "panelProductCatalog";
            panelProductCatalog.Size = new Size(742, 443);
            panelProductCatalog.TabIndex = 3;
            // 
            // ProductsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1231, 489);
            Controls.Add(panelProductCatalog);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ProductsForm";
            Text = "ProductsForm";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxDetails).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel1;
        private Label ProductDescriptiontext;
        private Label pricelblvalue;
        private Label Productnamelbl;
        private PictureBox pictureBoxDetails;
        private Label productnamelblvalue;
        private Label categorylbl;
        private Label Pricelbl;
        private Label categorylblvalue;
        private Label Stocklblvalue;
        private Label Descriptionlbl;
        private Label Stocklbl;
        private Panel panel2;
        private FlowLayoutPanel panelProductCatalog;
        private TextBox Searchtext;
        private Button Searchbtn;
    }
}