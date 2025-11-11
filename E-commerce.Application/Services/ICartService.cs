using E_commerce.DTOs.CartDtos;
using E_commerce.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Application.Services
{
    public interface ICartService
    {
        public void CreateCart(Cart cart);
        CartDto GetUserCart(int userId);
        public void SaveChanges();
    }
}
