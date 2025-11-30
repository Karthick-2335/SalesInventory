using System.Formats.Asn1;
using System.Globalization;
using System;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using CsvHelper.Configuration;
using CsvHelper;
using SalesInventory.Models.ManageSales;
using Application.DTOs;

namespace SalesInventory.Controllers
{
    public class ManageSalesController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IProductService _productService;
        private readonly ISalesService _salesService;
        private readonly IRegionService _regionService;
        private readonly IPaymentMethodService _paymentMethodService;
        private readonly ICustomerService _customerService;
        private const long FileSizeLimit = 10 * 1024 * 1024; // 10 MB
        public ManageSalesController(ICategoryService categoryService,IProductService productService,ISalesService salesService,IRegionService regionService,IPaymentMethodService paymentMethodService,ICustomerService customerService) 
        {
            _productService = productService;
            _categoryService = categoryService;
            _paymentMethodService = paymentMethodService;
            _regionService = regionService;
            _customerService = customerService;
            _salesService = salesService;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(IFormFile? file)
        {
            int _categoryId = 0,_productUniqueId = 0,_customerUniqueId = 0,_regionId = 0,_paymentId = 0;

            var dfd = await _salesService.GetAllAsync();
            var loop = await _productService.GetProdRevByDateAsync(new DateTime(2023-12-15),DateTime.Now);

            if (file == null)
            {
                ViewData["Error"] = "Please select a CSV file.";
                return View();
            }

            if (Path.GetExtension(file.FileName).ToLowerInvariant() != ".csv")
            {
                ViewData["Error"] = "Only .csv files are allowed.";
                return View();
            }

            if (file.Length == 0)
            {
                ViewData["Error"] = "Empty file.";
                return View();
            }

            if (file.Length > FileSizeLimit)
            {
                ViewData["Error"] = $"Max file size is {FileSizeLimit / (1024 * 1024)} MB.";
                return View();
            }

            try
            {
                using var stream = file.OpenReadStream();
                using var reader = new StreamReader(stream);

                var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true,
                    TrimOptions = TrimOptions.Trim,
                    MissingFieldFound = null
                };

                using var csv = new CsvReader(reader, config);
                csv.Context.RegisterClassMap<SalesRecordMap>();

                var records = csv.GetRecords<SalesData>().ToList();

                foreach(var items in records)
                {
                    if(!await _productService.ChkProductExistAsync(items.ProductId))
                    {
                        var productList = new ProductDto()
                        {
                            ProductId = items.ProductId,
                            ProductName = items.ProductName,
                            UnitPrice = items.UnitPrice
                        };
                        var getProdUniqueId = await _productService.CreateAsync(productList);
                        _productUniqueId = getProdUniqueId.ProductUniqueId;
                    }
                    

                    if(!await _categoryService.chkCategoryExistAsync(items.Category))
                    {
                        var categoryList = new CategoryDto()
                        {
                            CategoryName = items.Category
                        };
                        var getCategoryUniqueId = await _categoryService.CreateAsync(categoryList);
                        _categoryId = getCategoryUniqueId.CategoryId;
                    }
                    if(!await _paymentMethodService.chkPaymentExistAsync(items.PaymentMethod))
                    {
                        var paymentMethodList = new PaymentMethodDto()
                        {
                            ModeOfPayment = items.PaymentMethod
                        };
                        var getPaymentMethodUniqueId = await _paymentMethodService.CreateAsync(paymentMethodList);
                        _paymentId = getPaymentMethodUniqueId.PaymentId;
                    }
                    if(!await _regionService.ChkRegionExistAsync(items.Region))
                    {
                        var regionList = new RegionDto()
                        {
                            RegionName = items.Region
                        };
                        var getRegionUniqueId = await _regionService.CreateAsync(regionList);
                        _regionId = getRegionUniqueId.RegionId;
                    }
                    if(!await _customerService.chkCustomerExistAsync(items.CustomerId))
                    {
                        var customerList = new CustomerDto()
                        {
                            CustomerName = items.CustomerName,
                            CustomerEmail = items.CustomerEmail,
                            CustomerAddress = items.CustomerAddress,
                            CustomerId = items.CustomerId
                        };
                        var getCustomerUniqueId = await _customerService.CreateAsync(customerList);
                        _customerUniqueId = getCustomerUniqueId.CustomerUniqueId;
                    }

                    if(_productUniqueId > 0 && _categoryId > 0 && _paymentId > 0 && _regionId > 0 && _customerUniqueId > 0)
                    {
                        var salesList = new SalesDto()
                        {
                            OrderId = items.OrderId,
                            DateOfSale = items.DateOfSale,
                            QuantitySold = items.QuantitySold,
                            ShippingCost = items.ShippingCost,
                            Discount = items.Discount,
                            ProductUniqueId = _productUniqueId,
                            CategoryId = _categoryId,
                            PaymentId = _paymentId,
                            RegionId = _regionId,
                            CustomerUniqueId = _customerUniqueId,
                        };
                        var insertSales = await _salesService.CreateAsync(salesList);
                    }
                    
                }

                TempData["Success"] = $"Processed {records.Count} rows.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception hex)
            {
                ViewData["Error"] = "CSV header validation failed: " + hex.Message;
                return View();
            }
        }
    }
}
