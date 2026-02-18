using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using VoraPOS.Core.helpers;
using VoraPOS.Core.models;

namespace VoraPOS.Features
{
    public partial class InventoryPage : Page
    {
        private List<Product> _allProducts = new List<Product>();

        public InventoryPage()
        {
            InitializeComponent();
            LoadInventory();
        }

        private void LoadInventory()
        {
            try
            {
                // SQL updated to Join Categories if you want to populate CategoryName
                string sql = @"SELECT p.*, c.CategoryName 
                               FROM Inventory p 
                               LEFT JOIN Categories c ON p.CategoryID = c.CategoryID";

                _allProducts = DatabaseHelper.LoadData<Product>(sql);
                dgInventory.ItemsSource = _allProducts;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading inventory: " + ex.Message);
            }
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string filter = txtSearch.Text.ToLower();
            if (dgInventory != null)
            {
                dgInventory.ItemsSource = _allProducts
                    .Where(p => (p.ProductName?.ToLower().Contains(filter) ?? false) ||
                                (p.CategoryName?.ToLower().Contains(filter) ?? false) ||
                                (p.Barcode?.Contains(filter) ?? false))
                    .ToList();
            }
        }

        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Opening Add Item Window...");
        }

        private void EditItem_Click(object sender, RoutedEventArgs e)
        {
            if (dgInventory.SelectedItem is Product selectedProduct)
            {
                MessageBox.Show($"Editing: {selectedProduct.ProductName}");
            }
        }
    }
}