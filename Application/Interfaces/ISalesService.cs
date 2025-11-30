using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;

namespace Application.Interfaces
{
    public interface ISalesService
    {
        Task<SalesDto?> GetAsync(int id);
        Task<IEnumerable<SalesDto>> GetAllAsync();
        Task<SalesDto> CreateAsync(SalesDto dto);
        Task<bool> UpdateAsync(SalesDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
