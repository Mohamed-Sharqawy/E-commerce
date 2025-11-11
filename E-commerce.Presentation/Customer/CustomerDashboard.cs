using Autofac;
using E_commerce.Application.Mapper;
using E_commerce.Application.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace E_commerce.Presentation.Customer
{
    public partial class CustomerDashboard : Form
    {
        private int userId;
        private Login logForm;
        private readonly IUserService userService;

        private Panel selectedPanel;

        public CustomerDashboard(int userId)
        {
            InitializeComponent();
           
            this.WindowState = FormWindowState.Maximized;
            this.userId = userId;

            AssignClickEvents(productpanel, productpanel_Click);
            AssignClickEvents(OrderHistoryPanel, OrderHistoryPanel_Click);
            AssignClickEvents(CartPanel, CartPanel_Click);
            AssignClickEvents(logoutPanel, logoutPanel_Click);

            AddHoverEffects();

            LoadFormInPanel(new ProductsForm(userId));
            MoveNavigationPanel(productpanel);
            var Builder = AutoFac.Inject();
            userService = Builder.Resolve<IUserService>();
            MapsterConfig.RegisterMapsterConfiguration();
            loaduser(userId);
            SetFormBackgroundImage();
        }
        private void SetFormBackgroundImage()
        {
            try
            {
                
                this.BackgroundImage = Properties.Resources.reg;
                this.BackgroundImageLayout = ImageLayout.Stretch;
               
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading background image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void AddHoverEffects()
        {
            AddHoverToPanel(productpanel, Color.LightSeaGreen, Color.Teal);
            AddHoverToPanel(OrderHistoryPanel, Color.LightSeaGreen, Color.Teal);
            AddHoverToPanel(CartPanel, Color.LightSeaGreen, Color.Teal);
            AddHoverToPanel(logoutPanel, Color.FromArgb(255, 150, 150), Color.Teal);
        }

        private void AddHoverToPanel(Panel panel, Color hoverColor, Color normalColor)
        {
            panel.MouseEnter += (sender, e) =>
            {
                if (selectedPanel != panel)
                    panel.BackColor = hoverColor;
            };

            panel.MouseLeave += (sender, e) =>
            {
                if (selectedPanel != panel)
                    panel.BackColor = normalColor;
            };

            foreach (Control control in panel.Controls)
            {
                control.MouseEnter += (sender, e) =>
                {
                    if (selectedPanel != panel)
                        panel.BackColor = hoverColor;
                };

                control.MouseLeave += (sender, e) =>
                {
                    if (selectedPanel != panel)
                        panel.BackColor = normalColor;
                };
            }
        }

        public async void loaduser(int userId)
        {
            var logineduser = await userService.GetuserByIdAsync(userId);

            if (logineduser != null)
            {
                welcomlable.Text = $"Welcome, {logineduser.Name}";
            }
            else
            {
                welcomlable.Text = "Welcome!";
            }
        }

        private void AssignClickEvents(Panel panel, EventHandler eventHandler)
        {
            panel.Click += eventHandler;
            foreach (Control control in panel.Controls)
            {
                control.Click += eventHandler;
            }
        }

        private void MoveNavigationPanel(Panel panel)
        {
            if (selectedPanel != null && selectedPanel != logoutPanel)
            {
                selectedPanel.BackColor = Color.Teal;
            }
            else if (selectedPanel == logoutPanel)
            {
                selectedPanel.BackColor = Color.Teal; 
            }

            selectedPanel = panel;

            panel.BackColor = panel == logoutPanel ? Color.FromArgb(255, 128, 128) : Color.LightSeaGreen;
        }

        private void LoadFormInPanel(Form form)
        {
            homepanel.Controls.Clear();

            form.Dock = DockStyle.Fill;
            form.TopLevel = false;
            form.TopMost = true;
            form.FormBorderStyle = FormBorderStyle.None;

            homepanel.Controls.Add(form);
            form.Show();
        }

        private void productpanel_Click(object sender, EventArgs e)
        {
            MoveNavigationPanel(productpanel);
            LoadFormInPanel(new ProductsForm(userId));
        }

        private void CartPanel_Click(object sender, EventArgs e)
        {
            MoveNavigationPanel(CartPanel);
            LoadFormInPanel(new CartForm(userId));
        }

        private void OrderHistoryPanel_Click(object sender, EventArgs e)
        {
            MoveNavigationPanel(OrderHistoryPanel);
            LoadFormInPanel(new CustomerHistory(userId));
        }

        private void logoutPanel_Click(object sender, EventArgs e)
        {
            MoveNavigationPanel(logoutPanel);
            ReturnToLogin();
        }

        private void ReturnToLogin()
        {
            this.Hide();
            if (logForm == null || logForm.IsDisposed)
            {
                logForm = new Login();
            }
            logForm.Show();
        }
    }
}
