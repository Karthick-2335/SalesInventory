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
    public class RegionService : IRegionService
    {
        private readonly IRepository<Region> _repository;
        private readonly IRegionRepository _regionRepository;
        public RegionService(IRepository<Region> repository, IRegionRepository regionRepository)
        {
            _repository = repository;
            _regionRepository = regionRepository;
        }

        public async Task<bool> ChkRegionExistAsync(string regionName)
        {
            return await _regionRepository.ChkRegionExist(regionName);
        }

        public async Task<RegionDto> CreateAsync(RegionDto dto)
        {
            var regionObj = new Region()
            {
                RegionName = dto.RegionName,
            };
            await _repository.AddAsync(regionObj);
            dto.RegionId = regionObj.RegionId;
            return dto;
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<RegionDto>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<RegionDto?> GetAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateAsync(RegionDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
