using System.Linq;
using E_commerce.Application.Contracts;
using E_commerce.DTOs.OrderDTOs;
using E_commerce.DTOs.OrderItemDTOs;
using E_commerce.Models;
using Mapster;


namespace E_commerce.Application.Services
{
    public class OrderService : IOrderService
    {
        IGenericRepository<Order, int> _orderRepo;
        IOrderRepository _orderRepository;

        public OrderService(IGenericRepository<Order, int> orderrepo, IOrderRepository orderRepository)
        {
            _orderRepo = orderrepo;
            _orderRepository = orderRepository;
        }
        public List<OrderDto> GetAllOrder()
        {
            IQueryable<Order> allOrder = _orderRepository.GetAllOrder();
            var all = allOrder.ToList()
            .Adapt<List<OrderDto>>();
            return all;
        }
        public OrderDto GetOrderNumber(string ordernumber)
        {
            var order = _orderRepository.GetOrderNumber(ordernumber);
            return order.Adapt<OrderDto>();
        }

        public OrderDto CreateOrderDto(CreateOrderDto order)
        {
            var newOrder = order.Adapt<Order>();

            string orderNumber;
            do
            {
                orderNumber = GenerateOrderNumber();
            }
            while (_orderRepository.ExistsByOrderNumber(orderNumber));

            newOrder.OrderNumber = orderNumber;

            _orderRepo.create(newOrder);

            return newOrder.Adapt<OrderDto>();
        }

        private string GenerateOrderNumber() // GUID
        {
            return $"ORD-{DateTime.Now.Year}-{Guid.NewGuid().ToString("N").Substring(0,4).ToUpper()}";
        }
        public void UpdateOrderStatusByNumber(string orderNumber, OrderStatus newStatus)
        {
            var order = _orderRepository.GetOrderNumber(orderNumber);
            if (order == null)
                throw new Exception("Order not found");

            order.orderStatus = newStatus;
            _orderRepository.Update(order);
        }
        public void DeleteOrder(Order order)
        {
            if (order != null)
            {
                order.IsDeleted = true;
            }
            else
            {
                throw new Exception("Order not found");
            }
        }
        public int SaveOrder()
        {
            return _orderRepo.Save();
        }
        public List<OrderDto> GetAllOrdersByCustomerId(int customerId)
        {
            IQueryable<Order> allordersquery = _orderRepo.GetAll().Where(o => o.UserId == customerId);
            var allorders = allordersquery.ToList()
            .Adapt<List<OrderDto>>();
            return allorders;
        }

        //public void CreateOrder(CreateOrderDto order)
        //{
        //    Order newOrder = order.Adapt<Order>();
        //    _orderRepo.create(newOrder);
        //}


        //public void UpdateOrder(Order order)
        //{
        //    _orderRepo.Update(order);
        //}

        /// Update Status
        //public void UpdateOrderDto(OrderDto order)
        //{
        //    var o = order.Adapt<Order>();
        //    _orderRepo.Update(o);
        //}
        public void UpdateOrderDto(OrderDto order)
        {
            Order existingOrder = _orderRepo.GetById(order.OrderId);
            if (existingOrder != null)
            {
                existingOrder.Id = order.OrderId;
                existingOrder.OrderDate = order.O_OrderDate;
                existingOrder.UserId = order.CustomerId;
                existingOrder.IsDeleted = order.O_IsDeleted;
                existingOrder.orderStatus = order.O_Status;
                _orderRepo.Update(existingOrder);
            }
            else
            {
                throw new Exception("Order not found");
            }
        }

        //public void UpdateOrderStatus(int orderId, OrderStatus newStatus)
        //{
        //    _orderRepository.UpdateOrderStatus(orderId,newStatus);
        //}
    }
}
