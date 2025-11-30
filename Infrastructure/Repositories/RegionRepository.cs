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
    public class RegionRepository : IRepository<Region>,IRegionRepository
    {
        private readonly AppDbContext _db;
        public RegionRepository(AppDbContext db) 
        {
            _db = db;
        }

        public async Task AddAsync(Region entity)
        {
            await _db.Regions.AddAsync(entity);
            await _db.SaveChangesAsync();
        }

        public async Task<bool> ChkRegionExist(string regionName)
        {
            IQueryable<Region> query = _db.Regions;
            return await query.AnyAsync(c => c.RegionName == regionName);
        }

        public Task DeleteAsync(Region entity)
        {
            throw new NotImplementedException();
        }

        public Task<Region> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Region>> ListAsync()
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(Region entity)
        {
            throw new NotImplementedException();
        }
    }
}
