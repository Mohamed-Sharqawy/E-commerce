using E_commerce.DTOs.CategoryDTos;
using E_commerce.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Application.Services
{
    public interface ICategoryService
    {
        //public List<Category> GetAllCategories(int PageNumber = 1, int PageSize = 5);
        public List<CategoryDto> GetAllCategories();
        public void CreateCategory(CreateCategoryDTO category);
        public void DeleteCategory(Category category);
        public void DeleteCategory(int id);
        public void UpdateCategory(string name, int id);
        public CategoryDto GetCategoryById(int id);
        //public CategoryDto GetCategoryByName(string name);
        public int SaveCategory();
    }
}
