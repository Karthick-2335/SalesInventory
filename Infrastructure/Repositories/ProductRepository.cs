using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domains.Entities;
using Domains.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Infrastructure.Repositories
{
    public class ProductRepository : IRepository<Product>,IProductRepository
    {
        private readonly AppDbContext _db;

        public ProductRepository(AppDbContext db) 
        {
            _db = db;
        }

        public async Task AddAsync(Product entity)
        {
            await _db.Products.AddAsync(entity);
            await _db.SaveChangesAsync();
        }

        public async Task<bool> ChkProductExist(string productId)
        {
            IQueryable<Product> query = _db.Products;
            return await query.AnyAsync(c => c.ProductId == productId);
        }

        public Task DeleteAsync(Product entity)
        {
            throw new NotImplementedException();
        }

        public Task<Product> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Product>> GetProdReveByDate(DateTime fromDate, DateTime toDate)
        {
           
           return await _db.Products
                .AsNoTracking()
                .ToListAsync();
        }


        public Task<IEnumerable<Product>> ListAsync()
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(Product entity)
        {
            throw new NotImplementedException();
        }
    }
}
