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
    public class SalesService : ISalesService
    {
        private readonly IRepository<Sales> _repository;
        public SalesService(IRepository<Sales> repository)
        {
            _repository = repository;
        }

        public async Task<SalesDto> CreateAsync(SalesDto dto)
        {
            var salesObj = new Sales()
            {
                OrderId = dto.OrderId,
                DateOfSale = dto.DateOfSale,
                QuantitySold = dto.QuantitySold,
                ShippingCost = dto.ShippingCost,
                Discount = dto.Discount,
                ProductUniqueId = dto.ProductUniqueId,
                CategoryId = dto.CategoryId,
                PaymentId = dto.PaymentId,
                RegionId = dto.RegionId,
                CustomerUniqueId = dto.CustomerUniqueId,
            };
            await _repository.AddAsync(salesObj);
            dto.SalesId = salesObj.SalesId;
            return dto;
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<SalesDto>> GetAllAsync()
        {
            var getData = await _repository.ListAsync();
            return (List<SalesDto>)getData;
        }

        public Task<SalesDto?> GetAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateAsync(SalesDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
