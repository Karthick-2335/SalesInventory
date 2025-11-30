using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;

namespace Application.Interfaces
{
    public interface ICategoryService
    {
        Task<CategoryDto?> GetAsync(int id);
        Task<List<CategoryDto>> GetAllAsync();
        Task<CategoryDto> CreateAsync(CategoryDto dto);
        Task<bool> UpdateAsync(CategoryDto dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> chkCategoryExistAsync(string name);

    }
}
