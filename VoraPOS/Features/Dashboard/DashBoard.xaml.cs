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
                // 1. Get Today's Sales Total (Base USD)
                // Uses dbo.Sales table from your Vora_stage1 DB
                string salesSql = "SELECT ISNULL(SUM(TotalAmount), 0) FROM dbo.Sales WHERE CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE)";
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
                decimal totalSalesUSD = DatabaseHelper.ExecuteScalar<decimal>(salesSql, null);
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.

                // Calculate L.L. equivalent
                decimal exchangeRate = 89500m;
                decimal totalSalesLL = totalSalesUSD * exchangeRate;

                // Update both labels
                lblTodaySalesUSD.Text = $"${totalSalesUSD:N2}";
                lblTodaySalesLL.Text = $"{totalSalesLL:N0} L.L.";

                // 2. Get Low Stock Count (Items below 5 units)
                string stockSql = "SELECT COUNT(*) FROM dbo.Products WHERE StockQuantity < 5";
#pragma warning disable CS8625 
                int lowStock = DatabaseHelper.ExecuteScalar<int>(stockSql, null);
#pragma warning restore CS8625 
                lblLowStock.Text = lowStock.ToString();

                // 3. Get Transaction Count for Today
                string transSql = "SELECT COUNT(*) FROM dbo.Sales WHERE CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE)";
#pragma warning disable CS8625 
                int transCount = DatabaseHelper.ExecuteScalar<int>(transSql, null);
#pragma warning restore CS8625 
                lblTransactions.Text = transCount.ToString();

                // 4. Get Recent Sales List for the DataGrid
                string recentSql = "SELECT TOP 10 SaleID, SaleDate, TotalAmount FROM dbo.Sales ORDER BY SaleDate DESC";
                List<Sale> recentSales = DatabaseHelper.LoadData<Sale>(recentSql);
                dgRecentSales.ItemsSource = recentSales;
            }
            catch (Exception ex)
            {
                // Grounded error handling for your Windows 11 environment
                MessageBox.Show($"Database Connection Error: {ex.Message}", "VoraPOS", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}