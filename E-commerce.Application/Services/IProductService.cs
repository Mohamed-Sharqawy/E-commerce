using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_commerce.DTOs.CategoryDTos;
using E_commerce.DTOs.ProductDTOs;
using E_commerce.Models;

namespace E_commerce.Application.Services
{
    public interface IProductService
    {
        public List<ProductDto> GetAllProducts();
        public ProductDto CreateProduct(CreateProductDto product);
        public void DeleteProduct(int id);
        public ProductDto UpdateProduct(UpdateProductDto product);
        ProductDto UpdateProductforcustomer(ProductDto productDto);
        public ProductDto GetProductById(int id);
        public ProductDto GetProductByName(string name);
        public int SaveProduct();
    }
}
