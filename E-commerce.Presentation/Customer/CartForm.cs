using Autofac;
using E_commerce.Application.Services;
using E_commerce.DTOs.CartItemDTOs;
using E_commerce.DTOs.OrderDTOs;
using E_commerce.DTOs.OrderItemDTOs;
using E_commerce.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace E_commerce.Presentation.Customer
{
    public partial class CartForm : Form
    {
        private readonly int userId;
        private readonly IProductService productService;
        private readonly ICategoryService categoryService;
        private readonly ICartItemService cartItemService;
        private readonly ICartService cartService;
        private readonly IUserService userService;
        private readonly IOrderService orderService;
        private readonly IOrderItemService orderItemService;

        public CartForm(int userId)
        {
            InitializeComponent();
            this.userId = userId;
            var Builder = AutoFac.Inject();
            productService = Builder.Resolve<IProductService>();
            categoryService = Builder.Resolve<ICategoryService>();
            cartItemService = Builder.Resolve<ICartItemService>();
            categoryService = Builder.Resolve<ICategoryService>();
            userService = Builder.Resolve<IUserService>();
            orderService = Builder.Resolve<IOrderService>();
            cartService = Builder.Resolve<ICartService>();
            orderItemService = Builder.Resolve<IOrderItemService>();
            LoadCartItems();
            loaduser(userId);
        }
        private void LoadCartItems()
        {
            dataGridView1.Rows.Clear();
            dataGridView1.AllowUserToAddRows = false;

            var cart = cartService.GetUserCart(userId);
            var cartitems = cartItemService.GetAllCartItems().Where(c => c.C_CartId == cart.Id).ToList();

            foreach (var item in cartitems)
            {
                int rowIndex = dataGridView1.Rows.Add();
                var product = productService.GetProductById(item.C_ProductId);
                var productcategory = categoryService.GetCategoryById(product.CategoryId);

                dataGridView1.Rows[rowIndex].Cells["ProductNumber"].Value = product.Id;
                dataGridView1.Rows[rowIndex].Cells["ProductName"].Value = product.Product_Name;
                dataGridView1.Rows[rowIndex].Cells["ProductCategory"].Value = productcategory.CategoryName;
                dataGridView1.Rows[rowIndex].Cells["ProductQuantity"].Value = item.C_Quantity;
                dataGridView1.Rows[rowIndex].Cells["UnitPrice"].Value = product.Product_Price.ToString("C");
            }

            UpdateCartSummary();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int productId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ProductNumber"].Value);
            var cart = cartService.GetUserCart(userId);
            var product = productService.GetProductById(productId);


            if (dataGridView1.Columns[e.ColumnIndex].Name == "addQuantity")
            {

                var cartItem = cartItemService.GetAllCartItems()
                    .FirstOrDefault(c => c.C_CartId == cart.Id && c.C_ProductId == productId);

                if (cartItem != null)
                {
                    if (cartItem.C_Quantity >= product.Pro_Stock)
                    {
                        MessageBox.Show(" you can't add quantity more than the stock","Becarful", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        cartItem.C_Quantity += 1;
                        cartItemService.UpdateCartItem(cartItem);
                        cartItemService.SaveCartItem();
                    }
                }
            }
            else if (dataGridView1.Columns[e.ColumnIndex].Name == "removeQuantity")
            {
                var cartItem = cartItemService.GetAllCartItems().FirstOrDefault(c => c.C_CartId == cart.Id && c.C_ProductId == productId);

                if (cartItem != null)
                {
                    if (cartItem.C_Quantity > 1)
                    {
                        cartItem.C_Quantity -= 1;
                        cartItemService.UpdateCartItem(cartItem);
                    }
                    else
                    {
                        var deltedcartitem = cartItemService.getcartitembyid(cartItem.CartItemId);
                        cartItemService.DeleteCartItem(deltedcartitem);
                    }
                    cartItemService.SaveCartItem();
                }
            }
            else if (dataGridView1.Columns[e.ColumnIndex].Name == "DeleteProduct")
            {
                var cartItem = cartItemService.GetAllCartItems()
                    .FirstOrDefault(c => c.C_CartId == cart.Id && c.C_ProductId == productId);

                if (cartItem != null)
                {
                    var deltedcartitem = cartItemService.getcartitembyid(cartItem.CartItemId);
                    cartItemService.DeleteCartItem(deltedcartitem);
                    cartItemService.SaveCartItem();
                }
            }

            LoadCartItems();
        }
        private void UpdateCartSummary()
        {
            var cart = cartService.GetUserCart(userId);
            var cartitems = cartItemService.GetAllCartItems().Where(c => c.C_CartId == cart.Id).ToList();

            productsnumberlbl.Text = cartitems.Count.ToString();
            decimal totalPrice = cartitems.Sum(c =>
            {
                var product = productService.GetProductById(c.C_ProductId);
                return c.C_Quantity * product.Product_Price;
            });

            TotalAmountlbl.Text = totalPrice.ToString("C");
        }
        public async void loaduser(int userId)
        {
            var logineduser = await userService.GetuserByIdAsync(userId);


            Customernamelbl.Text = logineduser.Name;

        }

        private void PlaceOrderbtn_Click(object sender, EventArgs e)
        {

            var neworder = new CreateOrderDto
            {
                O_UserId = userId,
                O_OrderDate = DateTime.Now,
                O_Status = OrderStatus.Pending,
                IsDeleted = false
            };
            var createdOrder = orderService.CreateOrderDto(neworder);
            orderService.SaveOrder();
            var createdOrderfrom = orderService.GetOrderNumber(createdOrder.OrderNumber);
            var createdOrderorderid= createdOrderfrom.OrderId;

            var cart = cartService.GetUserCart(userId);
            var cartitems = cartItemService.GetAllCartItems().Where(c => c.C_CartId == cart.Id).ToList();

            foreach (var item in cartitems)
            {
                var neworderitem = new CreateOrderItemDto
                {
                    OI_ProductId = item.C_ProductId,
                    OI_Quantity = item.C_Quantity,
                    OI_OrderId = createdOrderorderid,
                    OI_Price = productService.GetProductById(item.C_ProductId).Product_Price,
                    IsDeleted = false
                };
                orderItemService.CreateOrderItem(neworderitem);
                orderItemService.SaveOrderItem();

                var deltedcartitem = cartItemService.getcartitembyid(item.CartItemId);
                cartItemService.DeleteCartItem(deltedcartitem);
                cartItemService.SaveCartItem();
                var product = productService.GetProductById(item.C_ProductId);
                product.Pro_Stock -= item.C_Quantity;
                productService.UpdateProductforcustomer(product);

            }

            LoadCartItems();
            MessageBox.Show($"Your order #{createdOrder.OrderId} has been placed successfully!", "Order Placed", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

    }
}