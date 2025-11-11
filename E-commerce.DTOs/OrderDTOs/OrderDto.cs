using E_commerce.DTOs.OrderItemDTOs;
using E_commerce.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.DTOs.OrderDTOs
{
    public class OrderDto
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public DateTime O_OrderDate { get; set; }
        public string OrderNumber { get; set; }
        public OrderStatus O_Status { get; set; }
        public decimal O_TotalAmount { get; set; }
        public bool O_IsDeleted { get; set; }


        
       


        public List<OrderItemDto> OrderItems { get; set; } = new();

        public override string ToString()
        {
            return $"Order Number: {OrderNumber} - OrderDate: {O_OrderDate:d} - TotalAmount: {O_TotalAmount:C} - Status: {O_Status}";
        }

    }
}
