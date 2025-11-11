using System.Drawing.Text;

namespace E_commerce.Presentation
{
    partial class Login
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
            
            //---------------------
            loginPanel = new Panel();
            label1 = new Label();
            RegisterLogin = new Button();
            Loginbutton = new Button();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            Password = new Label();
            UserName = new Label();
            loginPanel.SuspendLayout();
            SuspendLayout();
            // 
            // loginPanel
            // 
            //loginPanel.BackColor = Color.White;
            loginPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            loginPanel.BorderStyle = BorderStyle.FixedSingle;
            loginPanel.Controls.Add(label1);
            loginPanel.Controls.Add(RegisterLogin);
            loginPanel.Controls.Add(Loginbutton);
            loginPanel.Controls.Add(textBox3);
            loginPanel.Controls.Add(textBox2);
            loginPanel.Controls.Add(Password);
            loginPanel.Controls.Add(UserName);
            loginPanel.Location = new Point(150, 50);
            loginPanel.Name = "loginPanel";
            loginPanel.Size = new Size(500, 350);
            loginPanel.TabIndex = 0;
            loginPanel.BackColor = Color.Transparent;
            loginPanel.BorderStyle = BorderStyle.None;

            //loginPanel.AutoSize = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            //label1.Font=new Font("")
            label1.Location = new Point(115, 30);
            label1.Name = "label1";
            label1.Size = new Size(297, 54);
            label1.TabIndex = 6;
            label1.Text = "Welcome Back";
            label1.BackColor = Color.Transparent;
            label1.ForeColor = Color.White;

            // RegisterLogin
            // 
            RegisterLogin.BackColor = Color.Transparent;
            RegisterLogin.FlatAppearance.BorderSize = 0;
            RegisterLogin.FlatStyle = FlatStyle.Flat;
            RegisterLogin.Font = new Font("Segoe UI", 9F);
            RegisterLogin.ForeColor = Color.FromArgb(0, 122, 204);
            RegisterLogin.Location = new Point(150, 270);
            RegisterLogin.Name = "RegisterLogin";
            RegisterLogin.Size = new Size(200, 30);
            RegisterLogin.TabIndex = 5;
            RegisterLogin.Text = "Don't have an account? Register";
            RegisterLogin.ForeColor = Color.White;
            RegisterLogin.UseVisualStyleBackColor = false;
            RegisterLogin.Click += RegisterLogin_Click;
            // 
            // Loginbutton
            // 
            Loginbutton.BackColor = Color.FromArgb(0, 122, 204);
            Loginbutton.FlatAppearance.BorderSize = 0;
            Loginbutton.FlatStyle = FlatStyle.Flat;
            Loginbutton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            Loginbutton.ForeColor = Color.White;
            Loginbutton.Location = new Point(150, 215);
            Loginbutton.Name = "Loginbutton";
            Loginbutton.Size = new Size(200, 40);
            Loginbutton.TabIndex = 4;
            Loginbutton.Text = "Login";
            Loginbutton.UseVisualStyleBackColor = false;
            Loginbutton.Click += Loginbutton_Click;
            // 
            // textBox3
            // 
            textBox3.BackColor = Color.FromArgb(240, 240, 240);
            textBox3.BorderStyle = BorderStyle.None;
            textBox3.Font = new Font("Segoe UI", 12F);
            textBox3.Location = new Point(150, 165);
            textBox3.Name = "textBox3";
            textBox3.PasswordChar = '*';
            textBox3.Size = new Size(200, 27);
            textBox3.TabIndex = 3;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.FromArgb(240, 240, 240);
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = new Font("Segoe UI", 12F);
            textBox2.Location = new Point(150, 115);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(200, 27);
            textBox2.TabIndex = 2;
            // 
            // Password
            // 
            Password.AutoSize = true;
            Password.Font = new Font("Segoe UI", 9F);
            Password.ForeColor = Color.Gray;
            Password.Location = new Point(150, 145);
            Password.Name = "Password";
            Password.Size = new Size(70, 20);
            Password.TabIndex = 1;
            Password.Text = "Password";
            Password.BackColor = Color.Transparent;


            // 
            // UserName
            // 
            UserName.AutoSize = true;
            UserName.Font = new Font("Segoe UI", 9F);
            UserName.ForeColor = Color.Gray;
            UserName.Location = new Point(150, 95);
            UserName.Name = "UserName";
            UserName.Size = new Size(82, 20);
            UserName.TabIndex = 0;
            UserName.Text = "User Name";
            UserName.BackColor = Color.Transparent;

            // 
            // backgroundWorker2
            // 
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 240, 240);
            ClientSize = new Size(754, 496);
            Controls.Add(loginPanel);
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            loginPanel.ResumeLayout(false);
            loginPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        //private TextBox textBox3;
        //private TextBox textBox2;
        //private Label Password;
        //private Label UserName;
        //private Button Loginbutton;
        //private Button RegisterLogin;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label Password;
        private System.Windows.Forms.Label UserName;
        private System.Windows.Forms.Button Loginbutton;
        private System.Windows.Forms.Button RegisterLogin;
        private System.Windows.Forms.Panel loginPanel;
        private System.Windows.Forms.Label label1;
    }
}