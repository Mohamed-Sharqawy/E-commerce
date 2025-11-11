using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.DTOs.CartItemDTOs
{
    public class CartItemDto
    {
        public int CartItemId { get; set; }
        public int C_Quantity { get; set; }
        public int C_CartId { get; set; }
        public int C_ProductId { get; set; }
        public bool IsDeleted { get; set; } = false;

    }
}
