using Autofac;
using E_commerce.Application.Mapper;
using E_commerce.Application.Services;
using E_commerce.Context.Migrations;
using E_commerce.DTOs.CartDtos;
using E_commerce.DTOs.CartItemDTOs;
using E_commerce.DTOs.ProductDTOs;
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
    public partial class ProductsForm : Form
    {
        private readonly int userId;
        private readonly IProductService productService;
        private readonly ICategoryService categoryService;
        private readonly ICartItemService cartItemService;
        private readonly ICartService cartService;
        private List<ProductDto> allProducts;
        private ProductDto selectedProduct;
        public ProductsForm(int userId)
        {
            InitializeComponent();
            this.userId = userId;
            var Builder = AutoFac.Inject();
            productService = Builder.Resolve<IProductService>();
            categoryService = Builder.Resolve<ICategoryService>();
            cartItemService = Builder.Resolve<ICartItemService>();
            cartService = Builder.Resolve<ICartService>();
            MapsterConfig.RegisterMapsterConfiguration();
            allProducts = productService.GetAllProducts();
            LoadProducts(allProducts);
        }


        private void LoadProducts(List<ProductDto> allProducts)
        {
            panelProductCatalog.Controls.Clear();

            foreach (var product in allProducts)
            {
                var productcategory = categoryService.GetCategoryById(product.CategoryId);
                Panel card = new Panel
                {
                    Size = new Size(200, 270),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(5)
                };

                PictureBox pic = new PictureBox
                {
                    Size = new Size(150, 90),
                    Location = new Point(15, 15),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Image = string.IsNullOrEmpty(product.Pro_ImagePath) ? null : Image.FromFile(product.Pro_ImagePath)
                };
                card.Controls.Add(pic);

                Label lblName = new Label
                {
                    Text = product.Product_Name,
                    Location = new Point(10, 120),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold)
                };
                card.Controls.Add(lblName);

                Label lblPrice = new Label
                {
                    Text = $"${product.Product_Price}",
                    Location = new Point(10, 145),
                    AutoSize = true
                };
                card.Controls.Add(lblPrice);

                //Label lblCategory = new Label
                //{
                //    Text = productcategory.CategoryName,
                //    Location = new Point(10, 170),
                //    AutoSize = true
                //};
                //card.Controls.Add(lblCategory);

                Label lblStock = new Label
                {
                    Text = product.Pro_Stock > 0 ? $"In Stock: {product.Pro_Stock}" : "Out of Stock",
                    Location = new Point(10, 190),
                    AutoSize = true,
                    ForeColor = product.Pro_Stock > 0 ? Color.Green : Color.Red,
                    Font = new Font("Segoe UI", 9, FontStyle.Italic)
                };
                card.Controls.Add(lblStock);

                Button btnDetails = new Button
                {
                    Text = "Details",
                    Location = new Point(10, 210),
                    Size = new Size(80, 30)
                };
                btnDetails.Click += (s, e) =>
                {
                    productnamelblvalue.Text = product.Product_Name;
                    pricelblvalue.Text = $"${product.Product_Price}";
                    categorylblvalue.Text = productcategory.CategoryName;
                    Stocklblvalue.Text = product.Pro_Stock.ToString();
                    ProductDescriptiontext.Text = product.Pro_Description;

                    pictureBoxDetails.Image = !string.IsNullOrEmpty(product.Pro_ImagePath) ? Image.FromFile(product.Pro_ImagePath) : null;
                };
                card.Controls.Add(btnDetails);

                Button btnAddToCart = new Button
                {
                    Text = "Add to Cart",
                    Location = new Point(100, 210),
                    Size = new Size(90, 30),
                    Visible = product.Pro_Stock > 0
                };
                btnAddToCart.Click += (s, e) =>
                {
                    bool result = AddProductToCart(product.Id);
                    if (result)
                    {
                        MessageBox.Show($"{product.Product_Name} has been added to your cart.", "Product Added", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show($"Failed to add {product.Product_Name} to your cart.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };
                card.Controls.Add(btnAddToCart);

                panelProductCatalog.Controls.Add(card);
            }
        }

        private bool AddProductToCart(int productId)
        {
            var usercart = cartService.GetUserCart(userId);

            if (usercart == null)
            {
                Cart newcart = new Cart
                {
                    UserId = userId,
                    CreatedAt = DateTime.Now,
                    IsDeleted = false,
                };
                cartService.CreateCart(newcart);
                cartService.SaveChanges();
                usercart = cartService.GetUserCart(userId);

            }

            var existeingItem = cartItemService.GetAllCartItems()
                                               .FirstOrDefault(c => c.C_CartId == usercart.Id && c.C_ProductId == productId);
            if (existeingItem != null)
            {
                existeingItem.C_Quantity += 1;
                cartItemService.UpdateCartItem(existeingItem);
                cartItemService.SaveCartItem();
            }
            else
            {
                CreateCartItemDto newcartitem = new CreateCartItemDto
                {
                    C_ProductId = productId,
                    C_Quantity = 1,
                    C_CartId = usercart.Id
                };
                cartItemService.CreateCartItem(newcartitem);
                cartItemService.SaveCartItem();
            }
            return true;
        }


        #region search

        private void btnSearch_Click(object sender, EventArgs e)
        {
            PerformSearch();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (Searchtext.Text.Length > 2 || string.IsNullOrEmpty(Searchtext.Text))
            {
                PerformSearch();
            }
        }
        private void SelectProduct(ProductDto product)
        {
            if (product == null) return;

            selectedProduct = product;

            var productcategory = categoryService.GetCategoryById(product.CategoryId);

            productnamelblvalue.Text = product.Product_Name;
            pricelblvalue.Text = $"${product.Product_Price}";
            categorylblvalue.Text = productcategory.CategoryName;
            Stocklblvalue.Text = product.Pro_Stock.ToString();
            ProductDescriptiontext.Text = product.Pro_Description;

            pictureBoxDetails.Image = !string.IsNullOrEmpty(product.Pro_ImagePath)
                ? Image.FromFile(product.Pro_ImagePath)
                : null;
        }
        private void PerformSearch()
        {
            if (allProducts == null) return;

            string searchTerm = Searchtext.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(searchTerm))
            {
                LoadProducts(allProducts);
                if (allProducts.Count > 0)
                {
                    SelectProduct(allProducts.First());
                }
            }
            else
            {
                var searchResults = allProducts.Where(product =>
                    !string.IsNullOrEmpty(product.Product_Name) &&
                    product.Product_Name.ToLower().Contains(searchTerm)
                ).ToList();

                LoadProducts(searchResults);

                if (searchResults.Count > 0)
                {
                    SelectProduct(searchResults.First());
                }
                else
                {
                    selectedProduct = null;
                }
            }
        }

        #endregion
    }
}