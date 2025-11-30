using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;

namespace Application.Interfaces
{
    public interface IProductService
    {
        Task<ProductDto?> GetAsync(int id);
        Task<List<ProductDto>> GetAllAsync();
        Task<ProductDto> CreateAsync(ProductDto dto);
        Task<bool> UpdateAsync(ProductDto dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ChkProductExistAsync(string productId);
        Task<IEnumerable<ProductDto>> GetProdRevByDateAsync(DateTime fromDate, DateTime toDate);

    }
}
