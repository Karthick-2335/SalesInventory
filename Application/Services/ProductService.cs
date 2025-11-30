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
    public class ProductService : IProductService
    {
        private readonly IRepository<Product> _repository;
        private readonly IProductRepository _productRepository;
        public ProductService(IRepository<Product> repository, IProductRepository productRepository)
        {
            _repository = repository;
            _productRepository = productRepository;
        }

        public async Task<bool> ChkProductExistAsync(string productId)
        {
            return await _productRepository.ChkProductExist(productId);
        }

        public async Task<ProductDto> CreateAsync(ProductDto dto)
        {
            var productObj = new Product()
            {
                ProductId = dto.ProductId,
                ProductName = dto.ProductName,
                UnitPrice = dto.UnitPrice,
            };
            await _repository.AddAsync(productObj);
            dto.ProductUniqueId = productObj.ProductUniqueId;
            return dto;
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<ProductDto>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<ProductDto?> GetAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<ProductDto>> GetProdRevByDateAsync(DateTime fromDate, DateTime toDate)
        {
            return (IEnumerable<ProductDto>) await _productRepository.GetProdReveByDate(fromDate, toDate);
        }

       

        public Task<bool> UpdateAsync(ProductDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
