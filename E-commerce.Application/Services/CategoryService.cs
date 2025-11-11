using E_commerce.Application.Contracts;
using E_commerce.DTOs.CategoryDTos;
using E_commerce.Models;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Application.Services
{
    public class CategoryService : ICategoryService
    {
        //ICategoryRepository _CategoryRepo;
        IGenericRepository<Category, int> _CategoryRepo;

        public CategoryService(IGenericRepository<Category, int> catrepo)
        {
            _CategoryRepo = catrepo;
        }
        public List<CategoryDto> GetAllCategories()
        {
            IQueryable<Category> allcategoriesquery = _CategoryRepo.GetAll();
            var allcats = allcategoriesquery.ToList()
                .Adapt<List<CategoryDto>>();
            return allcats;
            //return _CategoryRepo.GetAll().ToList();
        }

        public void CreateCategory(CreateCategoryDTO category)
        {
            //Category newcat = new Category()
            //{
            //    Name = category.Name,
            //    Description = category.Description

            //};
            Category newcat = category.Adapt<Category>();
            _CategoryRepo.create(newcat);
        }

        public void DeleteCategory(Category category)
        {
            if (category != null)
            {
                category.IsDeleted = true;
            }
            else
            {
                throw new Exception("Category not found");
            }
            _CategoryRepo.delete(category);
        }
        public void DeleteCategory(int id)
        {
            var category = _CategoryRepo.GetById(id);
            if (category != null)
            {
                category.IsDeleted = true;
            }
            else
            {
                throw new Exception("Category not found");
            }
            //_CategoryRepo.delete(category);
        }

        public void UpdateCategory(Category category)
        { 
            _CategoryRepo.Update(category);
        }
        public CategoryDto GetCategoryById(int id)
        {
            var cat = _CategoryRepo.GetById(id);
            return cat.Adapt<CategoryDto>();
        }

        //public CategoryDto GetCategoryByName(string name)
        //{
        //    if (string.IsNullOrEmpty(name))
        //        return null;

        //    //return _CategoryRepo.GetAll().FirstOrDefault(c => c.Name.ToLower() == name.ToLower());
        //    //var cat  = _CategoryRepo.GetAll().FirstOrDefault(c => c.Name.ToLower() == name.ToLower());
        //    var cat1 = _CategoryRepo.GetByName(c => c.Name == name);
        //    return cat1.Adapt<CategoryDto>();
        //}

        public int SaveCategory()
        {
            return _CategoryRepo.Save();
        }

        public void UpdateCategory(string categoryName, int id)
        {
            var category = _CategoryRepo.GetById(id);
            if(category != null)
            {
                category.Name= categoryName;
                _CategoryRepo.Update(category);
            }
        }
    }
}
