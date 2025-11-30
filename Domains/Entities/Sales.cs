using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities
{
    public class Sales
    {
        [Key]
        public int SalesId { get; set; }
        public string? OrderId { get; set; }
        public string? DateOfSale { get; set; }
        public int QuantitySold { get; set; }
        public decimal ShippingCost { get; set; }
        public decimal Discount { get; set; }
        public int ProductUniqueId { get; set; }
        public int CategoryId { get; set; }
        public int PaymentId { get; set; }
        public int RegionId { get; set; }
        public int CustomerUniqueId { get; set; }
        public Product? Product { get; set; }
        public Customer? Customer { get; set; }
        public PaymentMethod? PaymentMethod { get; set; }
        public Category? Category { get; set; }
        public Region? Region { get; set; }
    }
}
