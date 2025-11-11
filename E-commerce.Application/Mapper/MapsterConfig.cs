using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_commerce.DTOs.CartDtos;
using E_commerce.DTOs.CartItemDTOs;
using E_commerce.DTOs.CategoryDTos;
using E_commerce.DTOs.OrderDTOs;
using E_commerce.DTOs.OrderItemDTOs;
using E_commerce.DTOs.ProductDTOs;
using E_commerce.DTOs.UserDTOs;
using E_commerce.Models;
using Mapster;
namespace E_commerce.Application.Mapper
{
    public class MapsterConfig
    {
        public static void RegisterMapsterConfiguration()
        {
            //Category
            TypeAdapterConfig<Category, CategoryDto>.NewConfig()
                .Map(dest => dest.CategoryId, src => src.Id)
                .Map(dest => dest.CategoryName, src => src.Name)
                .Map(dest => dest.Cat_Description, src => src.Description);

            TypeAdapterConfig<CreateCategoryDTO, Category>.NewConfig()
                .Map(dest => dest.Name, src => src.CategoryName)
                .Map(dest => dest.Description, src => src.Cat_Description);

            // Product
            TypeAdapterConfig<Product, ProductDto>.NewConfig()
                .Map(dest => dest.Id, src => src.Id)
                .Map(dest => dest.Product_Name, src => src.Name)
                .Map(dest => dest.Pro_Description, src => src.Description)
                .Map(dest => dest.Pro_ImagePath, src => src.ImagePath)
                .Map(dest => dest.Pro_Stock, src => src.Stock)
                .Map(dest => dest.Product_Price, src => src.Price);

            TypeAdapterConfig<CreateProductDto, Product>.NewConfig()
                .Map(dest => dest.Name, src => src.Product_Name)
                .Map(dest => dest.Description, src => src.Pro_Description)
                .Map(dest => dest.ImagePath, src => src.ImagePath)
                .Map(dest => dest.Stock, src => src.Stock)
                .Map(dest => dest.Price, src => src.Product_Price);

            // User
            TypeAdapterConfig<User, UserDto>.NewConfig()
                .Map(dest => dest.UserId, src => src.Id)
                .Map(dest => dest.UserName, src => src.Name)
                .Map(dest => dest.Email, src => src.Email)
                .Map(dest => dest.Password, src => src.Password);

            TypeAdapterConfig<CreateUserDto, User>.NewConfig()
                .Map(dest => dest.Name, src => src.UserName)
                .Map(dest => dest.Email, src => src.Email)
                .Map(dest => dest.Password, src => src.Password);

            // Order
            TypeAdapterConfig<Order, OrderDto>.NewConfig()
                .Map(dest => dest.OrderId, src => src.Id)
                .Map(dest => dest.OrderNumber, src => src.OrderNumber)
                .Map(dest => dest.O_OrderDate, src => src.OrderDate)
                .Map(dest => dest.O_Status, src => src.orderStatus)
                .Map(dest => dest.O_TotalAmount, src => src.TotalAmount)
                .Map(dest => dest.O_IsDeleted, src => src.IsDeleted)
                .Map(dest => dest.CustomerId, src => src.UserId)
                //.Map(dest => dest.O_TotalAmount,src => src.OrderItems != null? src.OrderItems
                //.Sum(oi => oi.Quantity * oi.UnitPrice): 0) //new  

                .Map(dest => dest.OrderItems, src => src.OrderItems);

            TypeAdapterConfig<CreateOrderDto, Order>.NewConfig()
                .Map(dest => dest.OrderDate, src => src.O_OrderDate)
                .Map(dest => dest.orderStatus, src => src.O_Status)
                .Map(dest => dest.UserId, src => src.O_UserId)
                .Map(dest => dest.IsDeleted, src => src.IsDeleted)
                .Map(dest => dest.OrderNumber, src => src.OrderNumber);




            // OrderItem
            TypeAdapterConfig<OrderItem, OrderItemDto>.NewConfig()
.Map(dest => dest.OrderItemId, src => src.Id)
                .Map(dest => dest.OI_Quantity, src => src.Quantity)
                .Map(dest => dest.OI_UnitPrice, src => src.UnitPrice)
                .Map(dest => dest.OI_OrderId, src => src.OrderId)
                .Map(dest => dest.OI_ProductId, src => src.ProductId)
                .Map(dest => dest.OI_IsDeleted, src => src.IsDeleted);


            TypeAdapterConfig<CreateOrderItemDto, OrderItem>.NewConfig()
                .Map(dest => dest.Quantity, src => src.OI_Quantity)
                .Map(dest => dest.OrderId, src => src.OI_OrderId)
                .Map(dest => dest.ProductId, src => src.OI_ProductId)
                .Map(dest => dest.UnitPrice, src => src.OI_Price)

                ;

            // CartItem
            TypeAdapterConfig<CartItem, CartItemDto>.NewConfig()
                .Map(dest => dest.CartItemId, src => src.Id)
                .Map(dest => dest.C_Quantity, src => src.Quantity)
                .Map(dest => dest.C_CartId, src => src.CartId)
                .Map(dest => dest.C_ProductId, src => src.ProductId);

            TypeAdapterConfig<CreateCartItemDto, CartItem>.NewConfig()
                .Map(dest => dest.Quantity, src => src.C_Quantity)
                .Map(dest => dest.CartId, src => src.C_CartId)
                .Map(dest => dest.ProductId, src => src.C_ProductId);
            //cart
            TypeAdapterConfig<Cart, CartDto>.NewConfig()
                .Map(dest => dest.Id, src => src.Id)
                .Map(dest => dest.UserId, src => src.UserId)
                .Map(dest => dest.CartItems, src => src.CartItems)
                .Map(dest => dest.IsDeleted, src => src.IsDeleted);

        }
    }
}