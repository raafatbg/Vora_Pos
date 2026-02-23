using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using VoraPOS.Core.helpers; // Required for DatabaseHelper
using VoraPOS.Core.models;

namespace VoraPOS.Features.Inventory
{
    public partial class NewItemWindow : Window
    {
        public Product NewProduct { get; private set; }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        public NewItemWindow()
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        {
            InitializeComponent();
            LoadCategoriesFromDb(); // Connect to SQL on startup
        }

        /// <summary>
        /// Pulls real categories from your Vora_stage1 database.
        /// </summary>
        private void LoadCategoriesFromDb()
        {
            try
            {
                // Querying your dbo.Categories table
                string sql = "SELECT CategoryID, CategoryName FROM dbo.Categories ORDER BY CategoryName ASC";
                var categories = DatabaseHelper.LoadData<Category>(sql);

                CategoryDropdown.ItemsSource = categories;

                if (CategoryDropdown.Items.Count > 0)
                    CategoryDropdown.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading categories: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // 1. Validation
            if (string.IsNullOrWhiteSpace(ItemNameInput.Text))
            {
                MessageBox.Show("Please enter a Product Name.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // 2. Map UI to Product Model
                NewProduct = new Product
                {
                    ProductName = ItemNameInput.Text.Trim(),
                    Barcode = SkuInput.Text.Trim(),
                    StockQuantity = int.TryParse(QuantityInput.Text, out int qty) ? qty : 0,
                    CostPrice = decimal.TryParse(CostPriceInput.Text, out decimal cp) ? cp : 0m,
                    SalePrice = decimal.TryParse(SalePriceInput.Text, out decimal sp) ? sp : 0m,
                    CategoryID = (int)(CategoryDropdown.SelectedValue ?? 1)
                };

                // 3. Save to SQL Server
                string insertSql = @"INSERT INTO dbo.Products 
                                   (ProductName, Barcode, CategoryID, CostPrice, SalePrice, StockQuantity) 
                                   VALUES (@ProductName, @Barcode, @CategoryID, @CostPrice, @SalePrice, @StockQuantity)";

                DatabaseHelper.Execute(insertSql, NewProduct);

                MessageBox.Show("Product added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving product: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        #region Input Validation
        private void PriceInput_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            var textBox = sender as System.Windows.Controls.TextBox;
            Regex regex = new Regex("[^0-9.]+");
            bool isForbidden = regex.IsMatch(e.Text);
            if (!isForbidden && e.Text == ".")
            {
                if (textBox != null && textBox.Text.Contains("."))
                    isForbidden = true;
            }
            e.Handled = isForbidden;
        }

        private void NumberInput_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }
        #endregion

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            if (e.ButtonState == MouseButtonState.Pressed)
                this.DragMove();
        }
    }
}