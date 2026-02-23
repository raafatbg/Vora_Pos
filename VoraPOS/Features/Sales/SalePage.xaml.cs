using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using VoraPOS.Core.helpers;
using VoraPOS.Core.models;

namespace VoraPOS.Features.Sales
{
    public partial class SalePage : Page
    {
        private List<Sale> _allSales = new List<Sale>();

        public SalePage()
        {
            InitializeComponent();
            LoadSalesHistory();
        }

        private void LoadSalesHistory()
        {
            try
            {
                _allSales = DatabaseHelper.LoadData<Sale>("SELECT * FROM dbo.Sales ORDER BY SaleDate DESC");
                dgSalesHistory.ItemsSource = _allSales;
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void UpdateStatistics()
        {
            var today = DateTime.Today;

            // Calculate totals
            decimal totalUSD = _allSales.Where(s => s.SaleDate.Date == today).Sum(s => s.TotalAmount);

            // Assuming exchange rate is 89,500
            decimal exchangeRate = 89500m;
            decimal totalLL = totalUSD * exchangeRate;

            // Update UI labels
            lblTodayTotalUSD.Text = $"${totalUSD:N2}";
            lblTodayTotalLL.Text = $"{totalLL:N0} L.L.";

            lblOrderCount.Text = _allSales.Count(s => s.SaleDate.Date == today).ToString(); // Fixed to count today's orders
        }

        private void NewSale_Click(object sender, RoutedEventArgs e)
        {
            NewSalesWindow win = new NewSalesWindow();
            win.ShowDialog(); // This stops the history page until the window is closed
            LoadSalesHistory();
        }

        private void txtSearchSales_TextChanged(object sender, TextChangedEventArgs e)
        {
            string filter = txtSearchSales.Text.Trim();
            if (string.IsNullOrEmpty(filter))
                dgSalesHistory.ItemsSource = _allSales;
            else
                dgSalesHistory.ItemsSource = _allSales.Where(s => s.SaleID.ToString().Contains(filter)).ToList();
        }

        private void Refresh_Click(object sender, RoutedEventArgs e) => LoadSalesHistory();

        private void ViewDetails_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is Sale s)
            {
                // Updated MessageBox to show both currencies
                MessageBox.Show($"Sale ID: {s.SaleID}\nTotal: ${s.TotalAmount:N2} | {s.TotalAmountLL:N0} L.L.");
            }
        }
    }
}