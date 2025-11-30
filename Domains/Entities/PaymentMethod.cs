using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities
{
    public class PaymentMethod
    {
        [Key]
        public int PaymentId { get; set; }
        public string? ModeOfPayment { get; set; }
        public ICollection<Sales>? Sales { get; set; }

    }
}
