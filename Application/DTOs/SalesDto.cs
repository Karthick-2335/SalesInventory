using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class SalesDto
    {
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
        public ProductDto? ProductDto { get; set; }
        public CustomerDto? CustomerDto { get; set; }
        public PaymentMethodDto? PaymentMethodDto { get; set; }
        public CategoryDto? CategoryDto { get; set; }
        public RegionDto? RegionDto { get; set; }
    }
}
