using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using VoraPOS.Core.helpers;
using VoraPOS.Core.models;

namespace VoraPOS.Features
{
    public partial class SalesPage : Page
    {
        private List<Product> _products = new List<Product>();
        private ObservableCollection<CartItem> _cart = new ObservableCollection<CartItem>();

        public SalesPage()
        {
            InitializeComponent();
            LoadProducts();
            dgCart.ItemsSource = _cart;
        }

        private void LoadProducts()
        {
            try
            {
                // Loading from dbo.Inventory table
                _products = DatabaseHelper.LoadData<Product>("SELECT * FROM dbo.Inventory");
                icProducts.ItemsSource = _products;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }

        private void ProductTile_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is Product product)
            {
                var existing = _cart.FirstOrDefault(i => i.ProductID == product.ProductID);

                if (existing != null)
                {
                    existing.Quantity++;
                }
                else
                {
                    _cart.Add(new CartItem
                    {
                        ProductID = product.ProductID,
                        ProductName = product.ProductName,
                        Price = product.SalePrice,
                        Quantity = 1
                    });
                }

                CalculateTotal();
            }
        }

        private void CalculateTotal()
        {
            lblGrandTotal.Text = $"{_cart.Sum(i => i.TotalPrice):N0} L.L.";
        }

        private void Checkout_Click(object sender, RoutedEventArgs e)
        {
            if (_cart.Count == 0) return;

            // Logic to save to dbo.Sales goes here
            MessageBox.Show("Order processed successfully!");
            _cart.Clear();
            CalculateTotal();
        }
    }

    public class CartItem : INotifyPropertyChanged
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }

        private int _quantity;
        public int Quantity
        {
            get => _quantity;
            set
            {
                _quantity = value;
                OnPropertyChanged(nameof(Quantity));
                OnPropertyChanged(nameof(TotalPrice));
            }
        }

        public decimal TotalPrice => Price * Quantity;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}