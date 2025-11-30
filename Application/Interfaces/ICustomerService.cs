using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;

namespace Application.Interfaces
{
    public interface ICustomerService
    {
        Task<CustomerDto?> GetAsync(int id);
        Task<List<CustomerDto>> GetAllAsync();
        Task<CustomerDto> CreateAsync(CustomerDto dto);
        Task<bool> UpdateAsync(CustomerDto dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> chkCustomerExistAsync(string customerid);

    }
}
