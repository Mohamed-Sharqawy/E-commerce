using E_commerce.DTOs.OrderDTOs;
using E_commerce.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Application.Contracts
{
    public interface IOrderRepository
    {
        public IQueryable<Order> GetAllOrder();
        public Order GetOrderNumber(string ordernumber);
        public bool ExistsByOrderNumber(string ordernumber);
        public void Update(Order order);
        //public void UpdateOrderStatus(int orderId, OrderStatus newStatus);

    }
}
