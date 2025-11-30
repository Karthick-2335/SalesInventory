using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domains.Entities;

namespace Application.DTOs
{
    public class RegionDto
    {
        public int RegionId { get; set; }

        public string? RegionName { get; set; }
        public ICollection<SalesDto>? SalesDto { get; set; }


    }
}
