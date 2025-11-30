using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Interfaces;
using Domains.Entities;
using Domains.Interfaces;

namespace Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IRepository<Category> _repository;
        private readonly ICategoryRepository _categoryRepository;
        public CategoryService(IRepository<Category> repository,ICategoryRepository categoryRepository)
        {
            _repository = repository;
            _categoryRepository = categoryRepository;
        }

        public async Task<CategoryDto> CreateAsync(CategoryDto dto)
        {
            var categoryObj = new Category()
            {
                CategoryName = dto.CategoryName
            };
            await _repository.AddAsync(categoryObj);
            dto.CategoryId = categoryObj.CategoryId;
            return dto;
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<CategoryDto>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<CategoryDto?> GetAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> chkCategoryExistAsync(string name)
        {
            return await _categoryRepository.chkCategoryExist(name);
        }

        public Task<bool> UpdateAsync(CategoryDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
