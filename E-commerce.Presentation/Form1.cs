using System.ComponentModel;
using System.Windows.Forms;
using Autofac;
using E_commerce.Application.Mapper;
using E_commerce.Application.Services;
using E_commerce.DTOs.CategoryDTos;
using E_commerce.DTOs.OrderDTOs;
using E_commerce.DTOs.ProductDTOs;
using E_commerce.Models;

namespace E_commerce.Presentation
{
    public partial class Form1 : Form
    {
        private ICategoryService _categoryService;
        private IProductService _productService;
        private IOrderService _orderService;
        private IOrderItemService _orderItemService;
        private IUserService _userService;

        public Form1()
        {
            InitializeComponent();
            var Builder = AutoFac.Inject();
            _categoryService = Builder.Resolve<ICategoryService>();
            _userService = Builder.Resolve<IUserService>();
            _productService = Builder.Resolve<IProductService>();
            _orderService = Builder.Resolve<IOrderService>();
            _orderItemService = Builder.Resolve<IOrderItemService>();
            _productBindingSource = new BindingSource();

            MapsterConfig.RegisterMapsterConfiguration();

            LoadCategories();
            LoadProducts();
            LoadOrders();
            SetFormBackgroundImage();

        }
        BindingSource _productBindingSource;
        List<ProductDto> _products;
        List<CategoryDto> _categories;
        List<OrderDto> _orders;
        BindingList<ProductDto> products;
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
        private void LoadCategories()
        {
            var categories = _categoryService.GetAllCategories();
            _categoriesListBox.DataSource = categories;
            _categoriesListBox.ValueMember = "CategoryId";
            _categoriesListBox.DisplayMember = "CategoryName";
        }

        // --- Category Management Event Handlers ---
        private void _addCategoryButton_Click(object sender, EventArgs e)
        {
            string newCategoryName = _categoryNameTextBox.Text.Trim();
            if (!string.IsNullOrEmpty(newCategoryName))
            {
                var dto = new CreateCategoryDTO { CategoryName = newCategoryName };
                _categoryService.CreateCategory(dto);
                _categoryService.SaveCategory();

                _categoryNameTextBox.Clear();
                LoadCategories();
            }
            else
            {
                MessageBox.Show("Please enter a category name.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void _editCategoryButton_Click(object sender, EventArgs e)
        {
            if (_categoriesListBox.SelectedItem is E_commerce.DTOs.CategoryDTos.CategoryDto selectedCat)
            {
                string newName = _categoryNameTextBox.Text.Trim();
                if (!string.IsNullOrEmpty(newName))
                {
                    _categoryService.UpdateCategory(newName, selectedCat.CategoryId);
                    _categoryService.SaveCategory();
                    LoadCategories();
                }
            }
            else
            {
                MessageBox.Show("Please select a category to edit.");
            }
        }
        private void _deleteCategoryButton_Click(object sender, EventArgs e)
        {
            if (_categoriesListBox.SelectedItem is CategoryDto selectedCat)
            {
                var confirm = MessageBox.Show(
                    $"Are you sure you want to delete category '{selectedCat.CategoryName}'?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    _categoryService.DeleteCategory(selectedCat.CategoryId);
                    _categoryService.SaveCategory();
                    LoadCategories();
                    MessageBox.Show("Category deleted successfully!");
                }
            }
            else
            {
                MessageBox.Show("Please select a category to Delete.");
            }
        }

        // --- Product Management Event Handlers ---

        private int? _lastClickedRow = null;
        private int? _lastClickedCol = null;
        //private void LoadProducts()
        //{
        //    var products = _productService.GetAllProducts();
        //    _productBindingSource.DataSource = products;
        //    _productsDataGridView.DataSource = _productBindingSource;
        //    _productBindingSource.AddingNew += (s, e) =>
        //    {
        //        CreateProductDto product = new CreateProductDto();
        //        e.NewObject = product;
        //        _productService.CreateProduct(product);
        //    };
        //    _productsDataGridView.UserDeletingRow += (sender, e) =>
        //    {
        //        if (e.Row.DataBoundItem is ProductDto product)
        //        {
        //            _productService.DeleteProduct(product.Id);
        //        }
        //    };

        //    // Handle Selection ? toggle product image
        //    _productPictureBox.Visible = false;

        //    // IMPORTANT: if LoadProducts() can be called more than once, unsubscribe previous handler first
        //    // _productsDataGridView.CellClick -= YourExistingHandler; // if applicable

        //    _productsDataGridView.CellClick += (s, e) =>
        //    {
        //        // ignore header clicks
        //        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

        //        if (!(_productsDataGridView.Rows[e.RowIndex].DataBoundItem is ProductDto product))
        //            return;

        //        // If the exact same cell (row+col) was clicked again -> toggle off (hide)
        //        if (_lastClickedRow == e.RowIndex && _lastClickedCol == e.ColumnIndex)
        //        {
        //            _productPictureBox.Image?.Dispose();
        //            _productPictureBox.Image = null;
        //            _productPictureBox.Visible = false;
        //            _lastClickedRow = null;
        //            _lastClickedCol = null;
        //            return;
        //        }

        //        // Otherwise try to load image for the clicked product
        //        string baseDir = AppDomain.CurrentDomain.BaseDirectory;
        //        string imagePath = Path.Combine(baseDir, product.Pro_ImagePath ?? string.Empty); // product.ImagePath expected like "Media\\file.jpg"

        //        if (!File.Exists(imagePath))
        //        {
        //            _productPictureBox.Image?.Dispose();
        //            _productPictureBox.Image = null;
        //            _productPictureBox.Visible = false;
        //            MessageBox.Show($"Could not load image: {imagePath}");
        //            _lastClickedRow = null;
        //            _lastClickedCol = null;
        //            return;
        //        }

        //        try
        //        {
        //            // Load without locking the file, clone into a Bitmap
        //            using (var fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.Read))
        //            using (var img = Image.FromStream(fs))
        //            {
        //                var bmp = new Bitmap(img);
        //                _productPictureBox.Image?.Dispose();
        //                _productPictureBox.Image = bmp;
        //                _productPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        //                _productPictureBox.Visible = true;

        //                // remember the exact cell clicked (row + column)
        //                _lastClickedRow = e.RowIndex;
        //                _lastClickedCol = e.ColumnIndex;
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            MessageBox.Show($"Error loading image: {ex.Message}");
        //            _productPictureBox.Visible = false;
        //            _lastClickedRow = null;
        //            _lastClickedCol = null;
        //        }
        //    };
        //}
        private void LoadProducts()
        {
            var products = _productService.GetAllProducts();
            _productBindingSource.DataSource = products;
            _productsDataGridView.DataSource = _productBindingSource;
            _productBindingSource.AddingNew += (s, e) =>
            {
                CreateProductDto product = new CreateProductDto();
                e.NewObject = product;
                _productService.CreateProduct(product);
            };
            _productsDataGridView.UserDeletingRow += (sender, e) =>
            {
                if (e.Row.DataBoundItem is ProductDto product)
                {
                    _productService.DeleteProduct(product.Id);
                }
            };

            // Handle Selection ? toggle product image
            _productPictureBox.Visible = false;

            // IMPORTANT: if LoadProducts() can be called more than once, unsubscribe previous handler first
            // _productsDataGridView.CellClick -= YourExistingHandler; // if applicable

            _productsDataGridView.CellClick += (s, e) =>
            {
                // ignore header clicks
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

                if (!(_productsDataGridView.Rows[e.RowIndex].DataBoundItem is ProductDto product))
                    return;

                // If the exact same cell (row+col) was clicked again -> toggle off (hide)
                if (_lastClickedRow == e.RowIndex && _lastClickedCol == e.ColumnIndex)
                {
                    //_productPictureBox.Image?.Dispose();
                    //_productPictureBox.Image = null;
                    //_productPictureBox.Visible = false;
                    //_lastClickedRow = null;
                    //_lastClickedCol = null;
                    return;
                }

                // Otherwise try to load image for the clicked product
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string imagePath = Path.Combine(baseDir, product.Pro_ImagePath ?? string.Empty); // product.ImagePath expected like "Media\\file.jpg"

                if (!File.Exists(imagePath))
                {
                    _productPictureBox.Image?.Dispose();
                    _productPictureBox.Image = null;
                    _productPictureBox.Visible = false;
                    MessageBox.Show($"Could not load image: {imagePath}");
                    _lastClickedRow = null;
                    _lastClickedCol = null;
                    return;
                }

                try
                {
                    // Load without locking the file, clone into a Bitmap
                    using (var fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    using (var img = Image.FromStream(fs))
                    {
                        var bmp = new Bitmap(img);
                        _productPictureBox.Image?.Dispose();
                        _productPictureBox.Image = bmp;
                        _productPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                        _productPictureBox.Visible = true;

                        // remember the exact cell clicked (row + column)
                        _lastClickedRow = e.RowIndex;
                        _lastClickedCol = e.ColumnIndex;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading image: {ex.Message}");
                    _productPictureBox.Visible = false;
                    _lastClickedRow = null;
                    _lastClickedCol = null;
                }
            };
        }

        private void _productSearchTextBox_TextChanged(object sender, EventArgs e)
        {
            string searchText = _productSearchTextBox.Text.Trim().ToLower();

            var filteredProducts = _productService.GetAllProducts()
                .Where(p => p.Product_Name.ToLower().Contains(searchText))
                .ToList();

            _productBindingSource.DataSource = filteredProducts;
            _productsDataGridView.DataSource = _productBindingSource;
        }
        private void _addProductButton_Click(object sender, EventArgs e)
        {
            var addForm = new AddNewProductForm();

            if (addForm.ShowDialog() == DialogResult.OK)
            {
                var dto = addForm.NewProduct;

                _productService.CreateProduct(dto);
                _productService.SaveProduct();

                LoadProducts();
                MessageBox.Show("Product added successfully!");
            }
        }


        private void _editProductButton_Click(object sender, EventArgs e)
        {
            if (_productsDataGridView.CurrentRow?.DataBoundItem is ProductDto selectedProd)
            {
                using (var form = new AddNewProductForm())
                {
                    form.txtName.Text = selectedProd.Product_Name;
                    form.txtDescription.Text = selectedProd.Pro_Description;
                    form.txtPrice.Text = selectedProd.Product_Price.ToString();
                    form.txtStock.Text = selectedProd.Pro_Stock.ToString();
                    form.txtImage.Text = selectedProd.Pro_ImagePath;

                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        var dto = new UpdateProductDto
                        {
                            Id = selectedProd.Id,
                            Name = form.txtName.Text,
                            Description = form.txtDescription.Text,
                            Price = decimal.Parse(form.txtPrice.Text),
                            Stock = int.Parse(form.txtStock.Text),
                            ImagePath = form.txtImage.Text
                        };

                        _productService.UpdateProduct(dto);
                        _productService.SaveProduct();
                        LoadProducts();
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a product to edit.");
            }
        }

        private void _deleteProductButton_Click(object sender, EventArgs e)
        {
            if (_productsDataGridView.CurrentRow?.DataBoundItem is ProductDto selectedProd)
            {
                var confirm = MessageBox.Show(
                    "Are you sure you want to delete this product?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    // Call the service
                    _productService.DeleteProduct(selectedProd.Id);
                    _productService.SaveProduct();

                    // Remove the row from the grid
                    _productBindingSource.Remove(selectedProd);

                    MessageBox.Show("Product deleted successfully ?");
                }
            }
            else
            {
                MessageBox.Show("Please select a product to delete.");
            }
        }


        // --- Order Tracking Event Handlers ---

        private void LoadOrders()
        {
            _ordersListBox.Items.Clear();
            var orders = _orderService.GetAllOrder();

            foreach (var order in orders)
            {
                _ordersListBox.Items.Add(order.ToString());
            }
        }
        private void loadOrder_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }
        private void _searchOrderButton_Click(object sender, EventArgs e)
        {
            string orderNumber = _orderSearchTextBox.Text.Trim();

            if (!string.IsNullOrEmpty(orderNumber))
            {
                var order1 = _orderService.GetOrderNumber(orderNumber);

                _ordersListBox.Items.Clear();

                if (order1 != null)
                {
                    _ordersListBox.Items.Add(
                        $" {order1.O_OrderDate:d} - {order1.O_TotalAmount:C} - {order1.O_Status}"
                    );
                    _ordersListBox.Items.Add("---- Items ----");
                    foreach (var item in order1.OrderItems)
                    {
                        _ordersListBox.Items.Add(item.ToString());
                    }
                }
                else
                {
                    MessageBox.Show("Order not found.");
                    LoadOrders();
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid Order Number.");
            }
        }
        private void _updateStatusButton_Click(object sender, EventArgs e)
        {
            string orderNumber = _orderSearchTextBox.Text.Trim();

            if (!string.IsNullOrEmpty(orderNumber))
            {
                var order = _orderService.GetOrderNumber(orderNumber);

                if (order != null)
                {
                    using (var frm = new UpdateStatusForm(orderNumber, _orderService))
                    {
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            LoadOrders();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Order not found.");
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid Order Number");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var loginForm = new Login();
            loginForm.Show();
            this.Hide();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }
    }
}

