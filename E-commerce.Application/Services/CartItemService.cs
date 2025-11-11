using E_commerce.Application.Contracts;
using E_commerce.DTOs.CartItemDTOs;
using E_commerce.Models;
using Mapster;

namespace E_commerce.Application.Services
{
    public class CartItemService : ICartItemService
    {
        //ICategoryRepository _CategoryRepo;
        IGenericRepository<CartItem, int> _cartitemRepo;

        public CartItemService(IGenericRepository<CartItem, int> itemrepo)
        {
            _cartitemRepo = itemrepo;
        }
        public List<CartItemDto> GetAllCartItems()
        {
            IQueryable<CartItem> cartItemsQuery = _cartitemRepo.GetAll();

            var cartItems = cartItemsQuery
                .ToList()
                .Adapt<List<CartItemDto>>();

            return cartItems;
        }
        //get cartitem by id
        public  CartItem getcartitembyid(int id)
        {
            var cartItem = _cartitemRepo.GetById(id);
            if (cartItem == null)
            {
                return null; // or handle the case when the cart item is not found
            }
            return cartItem;
        }

        public void CreateCartItem(CreateCartItemDto cartItem)
        {
            //CartItem cartIte = new CartItem()
            //{
            //    Quantity = cartItem.Quantity,
            //};
            CartItem newcatItem = cartItem.Adapt<CartItem>();
            _cartitemRepo.create(newcatItem);
        }

        public void DeleteCartItem(CartItem cartItem)
        {
            if (cartItem != null)
            {
                cartItem.IsDeleted = true;
            }
            else
            {
                throw new Exception("cartItem not found");
            }
            _cartitemRepo.delete(cartItem);
        }

        public void UpdateCartItem(CartItemDto cartItemDto)
        {
            var existingCartItem = _cartitemRepo.GetById(cartItemDto.CartItemId);

            if (existingCartItem != null)
            {
                existingCartItem.Quantity = cartItemDto.C_Quantity;
                existingCartItem.IsDeleted = cartItemDto.IsDeleted;
                existingCartItem.CartId = cartItemDto.C_CartId;
                existingCartItem.ProductId = cartItemDto.C_ProductId;

                _cartitemRepo.Update(existingCartItem);
            }
        }



        public int SaveCartItem()
        {
            return _cartitemRepo.Save();
        }

    }
}
