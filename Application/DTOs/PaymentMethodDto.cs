using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class PaymentMethodDto
    {
        public int PaymentId { get; set; }

        public string? ModeOfPayment { get; set; }
        public ICollection<SalesDto>? SalesDto { get; set; }

    }
}
