using Autofac;
using E_commerce.Application.Mapper;
using E_commerce.Application.Services;
using E_commerce.DTOs.OrderDTOs;
using E_commerce.DTOs.OrderItemDTOs;
using E_commerce.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Data;
using System.Drawing;

using System.Linq;
using System.Windows.Forms;

namespace E_commerce.Presentation.Customer
{
    public partial class CustomerHistory : Form
    {
        private int userId;
        private readonly IOrderService orderService;
        private readonly IOrderItemService orderItemService;
        private readonly IProductService productService;

        public CustomerHistory(int userId)
        {
            InitializeComponent();
            this.userId = userId;

            var builder = AutoFac.Inject();
            orderService = builder.Resolve<IOrderService>();
            orderItemService = builder.Resolve<IOrderItemService>();
            productService = builder.Resolve<IProductService>();
            MapsterConfig.RegisterMapsterConfiguration();

            LoadOrderHistorySummary();
        }

        private void LoadOrderHistorySummary()
        {
            try
            {
                dgvOrderHistorySummary.Rows.Clear();
                dgvOrderHistoryDetails.Rows.Clear();
                dgvOrderHistorySummary.AllowUserToAddRows = false;

                var orders = orderService.GetAllOrdersByCustomerId(userId);

                foreach (OrderDto order in orders.OrderByDescending(o => o.O_OrderDate))
                {
                    int rowIndex = dgvOrderHistorySummary.Rows.Add();

                    var totalprice = orderItemService.GetAllOrderItem()
                        .Where(o => o.OI_OrderId == order.OrderId)
                        .Sum(op => op.OI_Quantity * op.OI_UnitPrice);

                    dgvOrderHistorySummary.Rows[rowIndex].Cells["OrderId"].Value = order.OrderId;
                    dgvOrderHistorySummary.Rows[rowIndex].Cells["OderNum"].Value = order.OrderNumber;
                    dgvOrderHistorySummary.Rows[rowIndex].Cells["Oderdate"].Value = order.O_OrderDate.ToShortDateString();
                    dgvOrderHistorySummary.Rows[rowIndex].Cells["TotalAmount"].Value = totalprice.ToString("C");
                    dgvOrderHistorySummary.Rows[rowIndex].Cells["OderStatus"].Value = order.O_Status;

                    DataGridViewButtonCell cancelButtonCell = (DataGridViewButtonCell)dgvOrderHistorySummary.Rows[rowIndex].Cells["Cancleorder"];

                    if (order.O_Status == OrderStatus.Pending)
                    {

                        cancelButtonCell.ReadOnly = false;
                    }
                    else
                    {
                        cancelButtonCell.Value = "";
                        cancelButtonCell.ReadOnly = true;
                    }

                    dgvOrderHistorySummary.Rows[rowIndex].Tag = order;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading order history: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dgvOrderHistorySummary_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var selectedOrder = dgvOrderHistorySummary.Rows[e.RowIndex].Tag as OrderDto;
                if (selectedOrder == null) return;

                if (dgvOrderHistorySummary.Columns[e.ColumnIndex].Name == "Actions")
                {
                    DisplayOrderDetails(selectedOrder);
                }
                else if (dgvOrderHistorySummary.Columns[e.ColumnIndex].Name == "Cancleorder")
                {
                    if (selectedOrder.O_Status == OrderStatus.Pending)
                    {
                        CancelOrder(selectedOrder);
                    }
                }
            }
        }

        private void DisplayOrderDetails(OrderDto order)
        {
            try
            {
                dgvOrderHistoryDetails.Rows.Clear();
                dgvOrderHistoryDetails.AllowUserToAddRows = false;

                var orderitems = orderItemService.GetAllOrderItem()
                    .Where(o => o.OI_OrderId == order.OrderId);

                foreach (OrderItemDto item in orderitems)
                {
                    int rowIndex = dgvOrderHistoryDetails.Rows.Add();
                    var totalprice = item.OI_Quantity * item.OI_UnitPrice;

                    dgvOrderHistoryDetails.Rows[rowIndex].Cells["ProductName"].Value =
                        productService.GetProductById(item.OI_ProductId).Product_Name;
                    dgvOrderHistoryDetails.Rows[rowIndex].Cells["Quantity"].Value = item.OI_Quantity;
                    dgvOrderHistoryDetails.Rows[rowIndex].Cells["Price"].Value = item.OI_UnitPrice.ToString("C");
                    dgvOrderHistoryDetails.Rows[rowIndex].Cells["TotalPrice"].Value = totalprice.ToString("C");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error displaying order details: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CancelOrder(OrderDto selectedOrder)
        {
            var confirm = MessageBox.Show("Are you sure you want to cancel this order?", "Confirm Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    var orderitems = orderItemService.GetAllOrderItem().Where(o => o.OI_OrderId == selectedOrder.OrderId);
                    foreach (var item in orderitems)
                    {
                        var product = productService.GetProductById(item.OI_ProductId);
                        if (product != null)
                        {
                            product.Pro_Stock += item.OI_Quantity;
                            productService.UpdateProductforcustomer(product);
                            item.OI_IsDeleted = true;
                            orderItemService.UpdateOrderItem(item);
                            orderItemService.SaveOrderItem();
                        }
                    }

                    selectedOrder.O_Status = OrderStatus.Canceled;
                    selectedOrder.O_IsDeleted = true;
                    orderService.UpdateOrderDto(selectedOrder);
                    orderService.SaveOrder();

                    MessageBox.Show("Order status has been updated to Cancelled!", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadOrderHistorySummary();
                    dgvOrderHistoryDetails.Rows.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error cancelling order: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}