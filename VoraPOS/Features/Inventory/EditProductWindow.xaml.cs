using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using VoraPOS.Core.helpers;
using VoraPOS.Core.models;

namespace VoraPOS.Features.Inventory
{
    public partial class EditProductWindow : Window
    {
        private Product _product;

        // Constructor receives the product to be edited
        public EditProductWindow(Product productToEdit)
        {
            InitializeComponent();
            _product = productToEdit;
            LoadCategories();
            PopulateFields();
        }

        private void LoadCategories()
        {
            try
            {
                // Fetch categories for the dropdown
                CategoryDropdown.ItemsSource = DatabaseHelper.LoadData<Category>("SELECT * FROM dbo.Categories");
            }
            catch (Exception ex) { MessageBox.Show("Error loading categories: " + ex.Message); }
        }

        private void PopulateFields()
        {
            // Map the product properties to the UI textboxes
            ItemNameInput.Text = _product.ProductName;
            SkuInput.Text = _product.Barcode;
            CostPriceInput.Text = _product.CostPrice.ToString("F2");
            SalePriceInput.Text = _product.SalePrice.ToString("F2");
            QuantityInput.Text = _product.StockQuantity.ToString();
            CategoryDropdown.SelectedValue = _product.CategoryID;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Update statement for SQL Server
                string sql = @"UPDATE dbo.Products SET 
                               ProductName = @ProductName, Barcode = @Barcode, 
                               CostPrice = @CostPrice, SalePrice = @SalePrice, 
                               StockQuantity = @StockQuantity, CategoryID = @CategoryID 
                               WHERE ProductID = @ProductID";

                var parameters = new
                {
                    ProductName = ItemNameInput.Text.Trim(),
                    Barcode = SkuInput.Text.Trim(),
                    CostPrice = decimal.Parse(CostPriceInput.Text),
                    SalePrice = decimal.Parse(SalePriceInput.Text),
                    StockQuantity = int.Parse(QuantityInput.Text),
                    CategoryID = (int)CategoryDropdown.SelectedValue,
                    ProductID = _product.ProductID
                };

                DatabaseHelper.Execute(sql, parameters);
                MessageBox.Show("Product updated successfully!", "Update Complete");

                this.DialogResult = true; // Signals the InventoryPage to refresh
                this.Close();
            }
            catch (Exception ex) { MessageBox.Show("Update failed: " + ex.Message); }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e) => this.Close();

        #region Validation Helpers
        private void PriceInput_PreviewTextInput(object sender, TextCompositionEventArgs e) => e.Handled = new Regex("[^0-9.]+").IsMatch(e.Text);
        private void NumberInput_PreviewTextInput(object sender, TextCompositionEventArgs e) => e.Handled = new Regex("[^0-9]+").IsMatch(e.Text);
        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e) { if (e.ButtonState == MouseButtonState.Pressed) this.DragMove(); }
        #endregion
    }
}