using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Interfaces
{
    public interface IRegionRepository
    {
        Task<bool> ChkRegionExist(string regionName);

    }
}
