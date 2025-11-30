using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;

namespace Application.Interfaces
{
    public interface IRegionService
    {
        Task<RegionDto?> GetAsync(int id);
        Task<List<RegionDto>> GetAllAsync();
        Task<RegionDto> CreateAsync(RegionDto dto);
        Task<bool> UpdateAsync(RegionDto dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ChkRegionExistAsync(string regionName);

    }
}
