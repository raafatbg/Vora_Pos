using System;
using System.Collections.Generic;
using System.Text;

namespace VoraPOS.Core.models
{
    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? Barcode { get; set; } // Nullable for service-based items
        public int StockQuantity { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SalePrice { get; set; }
        public int CategoryID { get; set; }

        // Helper property to show Category Name in the UI (optional)
        public string? CategoryName { get; set; }

        // --- NEW: Calculated property for Lebanese Lira ---
        public decimal SalePriceLL
        {
            get
            {
                // Using 89,500 L.L. as the standard rate. 
                // The 'm' denotes a decimal value in C#.
                decimal exchangeRate = 89500m;
                return SalePrice * exchangeRate;
            }
        }
    }

    public class Category
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    public class Service
    {
        public int ServiceID { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int CategoryID { get; set; }

        // --- NEW: Calculated property for Services in L.L. ---
        public decimal PriceLL
        {
            get
            {
                decimal exchangeRate = 89500m;
                return Price * exchangeRate;
            }
        }
    }
}