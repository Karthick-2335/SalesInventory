using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities
{
    public class Region
    {
        [Key]
        public int RegionId { get; set; }
        public string? RegionName { get; set; }
        public ICollection<Sales>? Sales { get; set; }

    }
}
