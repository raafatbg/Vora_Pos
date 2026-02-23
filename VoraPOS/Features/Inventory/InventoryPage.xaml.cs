using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using VoraPOS.Core.helpers;
using VoraPOS.Core.models;
using VoraPOS.Features.Inventory;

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
                string sql = @"SELECT p.*, c.CategoryName 
                               FROM dbo.Products p 
                               LEFT JOIN dbo.Categories c ON p.CategoryID = c.CategoryID";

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
            NewItemWindow win = new NewItemWindow();
            if (win.ShowDialog() == true)
            {
                LoadInventory();
            }
        }

        private void EditItem_Click(object sender, RoutedEventArgs e)
        {
            // Improved logic: Grab the product directly from the button's data context
            if (sender is Button btn && btn.DataContext is Product selectedProduct)
            {
                EditProductWindow editWin = new EditProductWindow(selectedProduct);

                if (editWin.ShowDialog() == true)
                {
                    LoadInventory();
                }
            }
        }

        // --- NEW DELETE LOGIC ---
        private void DeleteItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is Product selectedProduct)
            {
                // Ask for confirmation before deleting
                MessageBoxResult result = MessageBox.Show(
                    $"Are you sure you want to delete '{selectedProduct.ProductName}'?\nThis action cannot be undone.",
                    "Confirm Delete",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        // Delete from the database
                        string sql = "DELETE FROM dbo.Products WHERE ProductID = @ProductID";

                        // Pass the selected product object to map the parameter
                        DatabaseHelper.Execute(sql, selectedProduct);

                        // Refresh the UI
                        LoadInventory();
                    }
                    catch (Exception ex)
                    {
                        // Note: If you have sales tied to this product, SQL Server might block the deletion due to foreign key constraints.
                        MessageBox.Show("Could not delete product. It might be linked to existing sales records.\n\nError details: " + ex.Message,
                                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}