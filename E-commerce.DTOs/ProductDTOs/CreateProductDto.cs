namespace E_commerce.DTOs.ProductDTOs
{
    public class CreateProductDto
    {
        public string Product_Name { get; set; }
        public decimal Product_Price { get; set; }
        public string? Pro_Description { get; set; }
        public string ImagePath { get; set; }
        public int Stock { get; set; }
    }
}
