using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using E_commerce.Application.Services;
using E_commerce.DTOs.OrderDTOs;
using E_commerce.Models;
using Microsoft.Data.SqlClient;

namespace E_commerce.Presentation
{
    public partial class UpdateStatusForm : Form
    {
        private IOrderService _orderService;
        private string _orderNumber;


        public UpdateStatusForm(string orderNumber, IOrderService orderService)
        {
            InitializeComponent();
            SetFormBackgroundImage();
            this._orderNumber = orderNumber;
            this._orderService = orderService;

            comboStatus.DataSource = Enum.GetValues(typeof(OrderStatus));
            var order = _orderService.GetOrderNumber(orderNumber);
            //if (order != null && Enum.TryParse(order.O_Status, out OrderStatus currentStatus))
            //{
            //    comboStatus.SelectedItem = currentStatus;
            //}
        }
        private void SetFormBackgroundImage()
        {
            try
            {
                this.BackgroundImage = Properties.Resources.form1;
                this.BackgroundImageLayout = ImageLayout.Stretch;

                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading background image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (comboStatus.SelectedItem == null)
            {
                MessageBox.Show("Please select a status.");
                return;
            }

            var newStatus = (OrderStatus)Enum.Parse(typeof(OrderStatus), comboStatus.SelectedItem.ToString());

            //_orderService.UpdateOrderStatus(orderId, newStatus);
            _orderService.UpdateOrderStatusByNumber(_orderNumber, newStatus);
            _orderService.SaveOrder();

            MessageBox.Show("Update Status Done");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

    }
}

