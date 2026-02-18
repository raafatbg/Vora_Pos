using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using VoraPOS.Core.helpers;
using VoraPOS.Core.models;

namespace VoraPOS.Features.Dashboard
{
    public partial class DashboardPage : Page
    {
        public DashboardPage()
        {
            InitializeComponent();
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                // 1. Get Today's Sales Total
                string salesSql = "SELECT ISNULL(SUM(TotalAmount), 0) FROM dbo.Sales WHERE CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE)";
                var totalSales = DatabaseHelper.LoadData<decimal>(salesSql).FirstOrDefault();
                lblTodaySales.Text = $"{totalSales:N0} L.L.";

                // 2. Get Low Stock Count (Items below 5 units) from the Inventory table
                string stockSql = "SELECT COUNT(*) FROM dbo.Inventory WHERE StockQuantity < 5";
                var lowStock = DatabaseHelper.LoadData<int>(stockSql).FirstOrDefault();
                lblLowStock.Text = lowStock.ToString();

                // 3. Get Transaction Count for Today
                string transSql = "SELECT COUNT(*) FROM dbo.Sales WHERE CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE)";
                var transCount = DatabaseHelper.LoadData<int>(transSql).FirstOrDefault();
                lblTransactions.Text = transCount.ToString();

                // 4. Get Recent Sales List
                string recentSql = "SELECT TOP 10 * FROM dbo.Sales ORDER BY SaleDate DESC";
                var recentSales = DatabaseHelper.LoadData<dynamic>(recentSql);
                dgRecentSales.ItemsSource = recentSales;
            }
            catch (Exception ex)
            {
                // Log error if needed for debugging
                System.Diagnostics.Debug.WriteLine($"Dashboard Error: {ex.Message}");
            }
        }
    }
}