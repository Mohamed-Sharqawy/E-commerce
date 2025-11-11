using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using E_commerce.Models;

namespace E_commerce.DTOs.OrderItemDTOs
{
    public class OrderItemDto
    {
        public int OrderItemId { get; set; }
        public int OI_Quantity { get; set; }
        public decimal OI_UnitPrice { get; set; }
        public int OI_OrderId { get; set; }
        public bool OI_IsDeleted { get; set; }
        public int OI_ProductId { get; set; }

        public override string ToString()
        {
            return   $"OrderItemId: {OrderItemId} - Quantity: {OI_Quantity:d} - UnitPrice: {OI_UnitPrice:C} - OrderId: {OI_OrderId} - ProductId: {OI_ProductId}";
        }
    }
}
