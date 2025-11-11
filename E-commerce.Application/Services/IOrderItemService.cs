using E_commerce.DTOs.OrderItemDTOs;
using E_commerce.Models;

namespace E_commerce.Application.Services
{
    public interface IOrderItemService
    {
        public List<OrderItemDto> GetAllOrderItem();
        public void CreateOrderItem(CreateOrderItemDto cartItem);
        public void DeleteOrderItem(OrderItem cartItem);
        public void UpdateOrderItem(OrderItemDto orderitem);
        public int SaveOrderItem();
    }
}
