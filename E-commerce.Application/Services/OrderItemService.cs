using E_commerce.Application.Contracts;
using E_commerce.DTOs.OrderItemDTOs;
using E_commerce.Models;
using Mapster;

namespace E_commerce.Application.Services
{
    public class OrderItemService : IOrderItemService
    {
        //ICategoryRepository _CategoryRepo;
        IGenericRepository<OrderItem, int> _orderitemRepo;

        public OrderItemService(IGenericRepository<OrderItem, int> orderitemrepo)
        {
            _orderitemRepo = orderitemrepo;
        }
        public List<OrderItemDto> GetAllOrderItem()
        {
            IQueryable<OrderItem> allcategoriesquery = _orderitemRepo.GetAll();
            var allcats = allcategoriesquery.ToList()
            .Adapt<List<OrderItemDto>>();
            return allcats;
            //return _orderitemRepo.GetAll().ToList();
        }

        public void CreateOrderItem(CreateOrderItemDto orderitem)
        {
            //OrderItem OrderIte = new OrderItem()
            //{
            //    Quantity = orderitem.Quantity,
            //    UnitPrice = orderitem.UnitPrice
            //};
            OrderItem newOrder = orderitem.Adapt<OrderItem>();
            _orderitemRepo.create(newOrder);
        }

        public void DeleteOrderItem(OrderItem orderitem)
        {
            if (orderitem != null)
            {
                orderitem.IsDeleted = true;
            }
            else
            {
                throw new Exception("OrderItem not found");
            }
            _orderitemRepo.delete(orderitem);
        }

        public void UpdateOrderItem(OrderItemDto orderitem)
        {
            var ord = _orderitemRepo.GetById(orderitem.OrderItemId);
            if (ord != null)
            {
                orderitem.Adapt(ord);
                ord.IsDeleted = orderitem.OI_IsDeleted;
                _orderitemRepo.Update(ord);
            }
            else
            {
                throw new Exception("OrderItem not found");
            }
        }

        public int SaveOrderItem()
        {
            return _orderitemRepo.Save();
        }
    }
}