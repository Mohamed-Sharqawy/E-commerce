using E_commerce.Application.Contracts;
using E_commerce.DTOs.CartDtos;
using E_commerce.DTOs.CartItemDTOs;
using E_commerce.Models;

namespace E_commerce.Application.Services
{
    public class CartService : ICartService
    {
        //ICategoryRepository _CategoryRepo;
        IGenericRepository<Cart, int> _cartRepo;

        public CartService(IGenericRepository<Cart, int> cart)
        {
            _cartRepo = cart;
        }

        public void CreateCart(Cart newcart)
        {
            _cartRepo.create(newcart);
        }
        // get user cart by user id
        public CartDto GetUserCart(int userId)
        {
            var userCart = _cartRepo.GetAll()
                                    .Where(c => c.UserId == userId && !c.IsDeleted)
                                    .FirstOrDefault();

            if (userCart == null)
                return null;

            var cartDto = new CartDto
            {
                Id = userCart.Id,
                UserId = userCart.UserId,
                CreatedAt = userCart.CreatedAt,

            };

            return cartDto;
        }
        //save changes
        public void SaveChanges()
        {
            _cartRepo.Save();
        }




    }
}
