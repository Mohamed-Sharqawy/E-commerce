namespace E_commerce.DTOs.OrderItemDTOs
{
    public class CreateOrderItemDto 
    {
        public int OI_Quantity { get; set; }
        public int OI_OrderId { get; set; }
        public decimal OI_Price { get; set; }
        public int OI_ProductId { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
