using E_commerce.DTOs.CartItemDTOs;
using E_commerce.Models;

namespace E_commerce.Application.Services
{
    public interface ICartItemService
    {
        public List<CartItemDto> GetAllCartItems();
        CartItem getcartitembyid(int id);
        public void CreateCartItem(CreateCartItemDto cartItem);
        public void DeleteCartItem(CartItem cartItem);
        //public void UpdateCartItem(CartItem cartItem);
        public int SaveCartItem();
        void UpdateCartItem(CartItemDto cartItem);
        
    }

}
