using E_commerce.Application.Contracts;
using E_commerce.Context;
using E_commerce.DTOs.OrderDTOs;
using E_commerce.DTOs.OrderItemDTOs;
using E_commerce.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.infrastructure
{
    public class OrderRepository : IOrderRepository
    {
        MyContext MyContext;
        public OrderRepository(MyContext myContext) 
        {
            MyContext = myContext;
        }

        public IQueryable<Order> GetAllOrder()
        {
            return MyContext.Orders.Include(oi => oi.OrderItems);
        }
        public Order GetOrderNumber(string ordernumber)
        {
            return MyContext.Orders.Include(o => o.OrderItems).Include(o => o.User)
                .FirstOrDefault(o => o.OrderNumber == ordernumber);
        }
        public bool ExistsByOrderNumber(string ordernumber)
        {
            return MyContext.Orders.Any(o => o.OrderNumber == ordernumber);
        }
        public void Update(Order order)
        {
            MyContext.Orders.Update(order);
            MyContext.SaveChanges();
        }
        //public void UpdateOrderStatus(int orderId, OrderStatus newStatus)
        //{
        //    var order = MyContext.Orders.FirstOrDefault(o => o.Id == orderId);

        //    if (order == null)
        //        throw new Exception("Order not found");

        //    order.orderStatus = newStatus;

        //    MyContext.SaveChanges();
        //}
    }
}
