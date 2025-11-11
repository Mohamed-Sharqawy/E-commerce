using E_commerce.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.DTOs.ProductDTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Product_Name { get; set; }
        public decimal Product_Price { get; set; }
        public string? Pro_Description { get; set; }
        public string Pro_ImagePath { get; set; }
        public int Pro_Stock { get; set; }
        public int CategoryId { get; set; }
        public Category ?Category { get; set; }
    }
}
