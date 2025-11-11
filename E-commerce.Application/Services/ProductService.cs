using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_commerce.Application.Contracts;
using E_commerce.DTOs.CategoryDTos;
using E_commerce.DTOs.ProductDTOs;
using E_commerce.Models;
using Mapster;

namespace E_commerce.Application.Services
{
    public class ProductService : IProductService
    {
        IGenericRepository<Product, int> _ProductRepo;

        public ProductService(IGenericRepository<Product, int> prorepo)
        {
            _ProductRepo = prorepo;
        }
        public List<ProductDto> GetAllProducts()
        {
            IQueryable<Product> allcategoriesquery = _ProductRepo.GetAll();
            var allcats = allcategoriesquery.ToList()
            .Adapt<List<ProductDto>>();
            return allcats;
            //return _ProductRepo.GetAll().ToList();
        }

        public ProductDto CreateProduct(CreateProductDto product)
        {
            var prod = product.Adapt<Product>();
            _ProductRepo.create(prod);

            return product.Adapt<ProductDto>();

            //    Product newcat = product.Adapt<Product>();
            //    _ProductRepo.create(newcat);
        }

        public void DeleteProduct(int id)
        {
            var prodect = _ProductRepo.GetById(id);
            if (prodect != null)
            {
                prodect.IsDeleted = true;
            }
            else
            {
                throw new Exception("Prodect not found");
            }
            //_ProductRepo.delete(prodect);
        }

        public ProductDto UpdateProduct(UpdateProductDto dto)
        {
            var prod = _ProductRepo.GetById(dto.Id); 
            if (prod == null) return null;

            dto.Adapt(prod); // يعبّي القيم

            // متعملش Update(prod) لأن EF متعقّب الكيان
            _ProductRepo.Save();

            return prod.Adapt<ProductDto>();
        }
        public ProductDto UpdateProductforcustomer(ProductDto productDto)
        {
            if (productDto == null) return null;

            var productEntity = _ProductRepo.GetById(productDto.Id);
            if (productEntity == null) return null;

            productEntity.Name = productDto.Product_Name;
            productEntity.Description = productDto.Pro_Description;
            productEntity.ImagePath = productDto.Pro_ImagePath;
            productEntity.Stock = productDto.Pro_Stock;
            productEntity.Price = productDto.Product_Price;

            _ProductRepo.Save();
            return new ProductDto
            {
                Id = productEntity.Id,
                Product_Name = productEntity.Name,
                Pro_Description = productEntity.Description,
                Pro_ImagePath = productEntity.ImagePath,
                Pro_Stock = productEntity.Stock,
                Product_Price = productEntity.Price
            };
        }

        public ProductDto GetProductById(int id)
        {
            if (id <= 0)
                    return null;
            var cat = _ProductRepo.GetById(id);
            return cat.Adapt<ProductDto>();
        }
        public ProductDto GetProductByName(string name)
        {
            if (string.IsNullOrEmpty(name))
                return null;

            //return _CategoryRepo.GetAll().FirstOrDefault(c => c.Name.ToLower() == name.ToLower());
            //var cat  = _CategoryRepo.GetAll().FirstOrDefault(c => c.Name.ToLower() == name.ToLower());
            var cat1 = _ProductRepo.GetByName(c => c.Name == name);
            return cat1.Adapt<ProductDto>();
        }

        public int SaveProduct()
        {
            return _ProductRepo.Save();
        }


    }
}
