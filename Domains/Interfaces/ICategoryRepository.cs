using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domains.Entities;

namespace Domains.Interfaces
{
    public interface ICategoryRepository
    {
       Task<bool> chkCategoryExist(string name);
    }
}
