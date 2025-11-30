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
    public class CustomerService : ICustomerService
    {
        private readonly IRepository<Customer> _repository;
        private readonly ICustomerRepository _customerRepository;
        public CustomerService(IRepository<Customer> repository,ICustomerRepository customerRepository) 
        {
            _repository = repository;
            _customerRepository = customerRepository;
        }

        public async Task<bool> chkCustomerExistAsync(string customerid)
        {
            return await _customerRepository.ChkCustomerExist(customerid);
        }

        public async Task<CustomerDto> CreateAsync(CustomerDto dto)
        {
            var customerObj = new Customer()
            {
                CustomerId = dto.CustomerId,
                CustomerName = dto.CustomerName,
                CustomerEmail = dto.CustomerEmail,
                CustomerAddress = dto.CustomerAddress
            };
            await _repository.AddAsync(customerObj);
            dto.CustomerUniqueId = customerObj.CustomerUniqueId;
            return dto;
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<CustomerDto>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<CustomerDto?> GetAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateAsync(CustomerDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
