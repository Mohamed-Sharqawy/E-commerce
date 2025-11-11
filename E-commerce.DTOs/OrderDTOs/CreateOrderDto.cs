using E_commerce.Models;

namespace E_commerce.DTOs.OrderDTOs
{
    public class CreateOrderDto
    {
        public int ?Id { get; set; }
        public DateTime O_OrderDate { get; set; }
        public string OrderNumber { get; set; }
        public int O_UserId { get; set; }
        //
        
        public bool IsDeleted { get; set; } = false;    
        public OrderStatus O_Status { get; set; }= OrderStatus.Pending; 
    }
}
