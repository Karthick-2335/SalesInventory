using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domains.Entities;

namespace Domains.Interfaces
{
    public interface IProductRepository
    {
        Task<bool> ChkProductExist(string productId);
        Task<IEnumerable<Product>> GetProdReveByDate(DateTime fromDate, DateTime toDate);

    }
}
