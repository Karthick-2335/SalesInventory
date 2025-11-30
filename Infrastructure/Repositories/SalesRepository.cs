using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domains.Entities;
using Domains.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class SalesRepository : IRepository<Sales>
    {
        private readonly AppDbContext _db;
        public SalesRepository(AppDbContext db) 
        {
            _db = db; 
        }

        public async Task AddAsync(Sales entity)
        {
            await _db.Sales.AddAsync(entity);
            await _db.SaveChangesAsync();
        }

        public Task DeleteAsync(Sales entity)
        {
            throw new NotImplementedException();
        }

        public Task<Sales> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Sales>> ListAsync()
        {
            return await _db.Sales.ToListAsync();
        }

        public Task UpdateAsync(Sales entity)
        {
            throw new NotImplementedException();
        }
    }
}
