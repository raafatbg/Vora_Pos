using System;
using System.Collections.Generic;
using System.Text;

namespace VoraPOS.Core.models
{
    public class Sale
    {
        public int SaleID { get; set; }
        public int CustomerID { get; set; }
        public DateTime SaleDate { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; } // USD

        // --- Calculated L.L. property ---
        public decimal TotalAmountLL
        {
            get { return TotalAmount * 89500m; }
        }
    }

    public class SaleItem
    {
        public int SaleItemID { get; set; }
        public int SaleID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; } // USD

        // --- Calculated L.L. property ---
        public decimal UnitPriceLL
        {
            get { return UnitPrice * 89500m; }
        }

        // --- Helpful for Cart/Receipt UI ---
        public decimal SubTotal => Quantity * UnitPrice;
        public decimal SubTotalLL => SubTotal * 89500m;
    }

    public class Expense
    {
        public int ExpenseID { get; set; }
        public string Category { get; set; } = "General";

        // Native currency for Expenses is Lebanese Lira (L.L.)
        public decimal Amount { get; set; }

        public string? Description { get; set; }
        public DateTime ExpenseDate { get; set; } = DateTime.Now;

        // Calculates USD by dividing the L.L. amount
        public decimal AmountUSD => Amount / 89500m;
    }

    public class DailyReport
    {
        public int ReportID { get; set; }
        public DateTime ReportDate { get; set; }
        public int TotalSalesCount { get; set; }

        public decimal GrossRevenue { get; set; } // Native USD
        public decimal TotalExpenses { get; set; } // Native L.L. 
        public decimal NetProfit { get; set; } // Native USD

        public string ReportStatus { get; set; } = "Open";

        // Calculated fields for the UI
        public decimal GrossRevenueLL => GrossRevenue * 89500m;

        // Divide L.L. to get USD for the Reports UI
        public decimal TotalExpensesUSD => TotalExpenses / 89500m;

        public decimal NetProfitLL => NetProfit * 89500m;
    }
}