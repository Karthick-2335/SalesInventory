using CsvHelper.Configuration;

namespace SalesInventory.Models.ManageSales
{
    public class SalesData
    {
        public string OrderId { get; set; } = "";
        public string ProductId { get; set; } = "";
        public string CustomerId { get; set; } = "";
        public string ProductName { get; set; } = "";
        public string Category { get; set; } = "";
        public string Region { get; set; } = "";
        public string DateOfSale { get; set; } = ""; 
        public int QuantitySold { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal ShippingCost { get; set; }
        public string PaymentMethod { get; set; } = "";
        public string CustomerName { get; set; } = "";
        public string CustomerEmail { get; set; } = "";
        public string CustomerAddress { get; set; } = "";
    }
    public sealed class SalesRecordMap : ClassMap<SalesData>
    {
        public SalesRecordMap()
        {
            Map(m => m.OrderId).Name("Order ID");
            Map(m => m.ProductId).Name("Product ID");
            Map(m => m.CustomerId).Name("Customer ID");
            Map(m => m.ProductName).Name("Product Name");
            Map(m => m.Category).Name("Category");
            Map(m => m.Region).Name("Region");
            Map(m => m.DateOfSale).Name("Date of Sale");
            Map(m => m.QuantitySold).Name("Quantity Sold");
            Map(m => m.UnitPrice).Name("Unit Price");
            Map(m => m.Discount).Name("Discount");
            Map(m => m.ShippingCost).Name("Shipping Cost");
            Map(m => m.PaymentMethod).Name("Payment Method");
            Map(m => m.CustomerName).Name("Customer Name");
            Map(m => m.CustomerEmail).Name("Customer Email");
            Map(m => m.CustomerAddress).Name("Customer Address");
        }
    }
}
