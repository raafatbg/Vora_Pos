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
        public decimal TotalAmount { get; set; }
    }

    public class SaleItem
    {
        public int SaleItemID { get; set; }
        public int SaleID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
    public class Expense
    {
        public int ExpenseID { get; set; }
        public string Category { get; set; } = "General";
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public DateTime ExpenseDate { get; set; } = DateTime.Now;
    }

    public class DailyReport
    {
        public int ReportID { get; set; }
        public DateTime ReportDate { get; set; }
        public int TotalSalesCount { get; set; }
        public decimal GrossRevenue { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal NetProfit { get; set; }
        public string ReportStatus { get; set; } = "Open";
    }
}
