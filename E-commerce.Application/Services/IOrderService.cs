using E_commerce.DTOs.OrderDTOs;
using E_commerce.Models;

namespace E_commerce.Application.Services
{
    public interface IOrderService
    {
        public List<OrderDto> GetAllOrder();
        public OrderDto CreateOrderDto(CreateOrderDto order); // GUid
        public void DeleteOrder(Order order);
        public int SaveOrder();
        public OrderDto GetOrderNumber(string ordernumber);
        void UpdateOrderDto(OrderDto orderDto);
        public void UpdateOrderStatusByNumber(string orderNumber, OrderStatus newStatus);
        List<OrderDto> GetAllOrdersByCustomerId(int customerId);

        //public void CreateOrder(CreateOrderDto order);
        //public void UpdateOrder(Order order);
        //public void UpdateOrderStatus(int orderId, OrderStatus newStatus);
        //public void UpdateOrderDto(OrderDto order);
    }
}
