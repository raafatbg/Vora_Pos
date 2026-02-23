using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using VoraPOS.Core.helpers;
using VoraPOS.Core.models;

namespace VoraPOS.Features
{
    public partial class NewSalesWindow : Window
    {
        private List<Product> _allProducts = new List<Product>();
        private List<Service> _allServices = new List<Service>();
        private List<Customer> _allCustomers = new List<Customer>();
        private ObservableCollection<CartItem> _cart = new ObservableCollection<CartItem>();

        // Set the global exchange rate for POS logic
        private readonly decimal ExchangeRate = 89500m;

        public NewSalesWindow()
        {
            InitializeComponent();
            LoadInitialData();
            dgCart.ItemsSource = _cart;
        }

        private void LoadInitialData()
        {
            try
            {
                // Load Products, Services, and Customers
                _allProducts = DatabaseHelper.LoadData<Product>("SELECT * FROM dbo.Products");
                icProducts.ItemsSource = _allProducts;

                _allServices = DatabaseHelper.LoadData<Service>("SELECT * FROM dbo.Services");
                icServices.ItemsSource = _allServices;

                _allCustomers = DatabaseHelper.LoadData<Customer>("SELECT * FROM dbo.Customers");
                cmbCustomers.ItemsSource = _allCustomers;

                // Auto-select Guest (CustomerID: 1)
                var guest = _allCustomers.FirstOrDefault(c => c.CustomerID == 1);
                if (guest != null) cmbCustomers.SelectedValue = guest.CustomerID;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading inventory: " + ex.Message);
            }
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string query = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(query)) { icProducts.ItemsSource = _allProducts; return; }

            // Barcode Match
            var barcodeMatch = _allProducts.FirstOrDefault(p => p.Barcode == query);
            if (barcodeMatch != null)
            {
                AddToCart(barcodeMatch.ProductID, barcodeMatch.ProductName, barcodeMatch.SalePrice, false);
                txtSearch.Clear();
                return;
            }

            // Text Search
            string lowerQuery = query.ToLower();
            icProducts.ItemsSource = _allProducts.Where(p => p.ProductName.ToLower().Contains(lowerQuery)).ToList();
            var suggestions = _allProducts.Where(p => p.ProductName.ToLower().StartsWith(lowerQuery))
                .Select(p => new SearchSuggestion { Name = p.ProductName, OriginalItem = p }).ToList();
            suggestions.AddRange(_allServices.Where(s => s.ServiceName.ToLower().StartsWith(lowerQuery))
                .Select(s => new SearchSuggestion { Name = s.ServiceName, OriginalItem = s }));
            lstSearchSuggestions.ItemsSource = suggestions;
        }

        private void AddToCart(int id, string name, decimal priceUSD, bool isService)
        {
            var item = _cart.FirstOrDefault(i => i.ProductName == name && i.IsService == isService);
            if (item != null)
            {
                item.Quantity++;
            }
            else
            {
                _cart.Add(new CartItem
                {
                    ItemID = id,
                    ProductName = name,
                    Price = priceUSD,
                    Quantity = 1,
                    IsService = isService,
                    ExchangeRate = this.ExchangeRate // Pass the rate to the item
                });
            }
            CalculateTotal();
        }

        private void CalculateTotal()
        {
            decimal totalUSD = _cart.Sum(i => i.TotalPrice);
            decimal totalLL = totalUSD * ExchangeRate;

            lblSubtotalUSD.Text = $"${totalUSD:N2}";
            lblSubtotalLL.Text = $"{totalLL:N0} L.L.";

            lblGrandTotalUSD.Text = $"${totalUSD:N2}";
            lblGrandTotalLL.Text = $"{totalLL:N0} L.L.";
        }

        private void Checkout_Click(object sender, RoutedEventArgs e)
        {
            if (!_cart.Any() || cmbCustomers.SelectedValue == null) return;
            try
            {
                int cId = (int)cmbCustomers.SelectedValue;
                decimal totalUSD = _cart.Sum(i => i.TotalPrice);

                // Note: The total is saved to dbo.Sales natively in USD. 
                // We do NOT multiply it before saving it to the database.
                string sql = "INSERT INTO dbo.Sales (SaleDate, TotalAmount, CustomerID) OUTPUT INSERTED.SaleID VALUES (GETDATE(), @Total, @Cid)";
                int saleId = DatabaseHelper.ExecuteScalar<int>(sql, new { Total = totalUSD, Cid = cId });

                foreach (var item in _cart)
                {
                    // Items are saved natively in USD
                    DatabaseHelper.Execute("INSERT INTO dbo.SaleItems (SaleID, ProductID, Quantity, UnitPrice) VALUES (@Sid, @Pid, @Qty, @Price)",
                        new { Sid = saleId, Pid = item.ItemID, Qty = item.Quantity, Price = item.Price });
                }

                MessageBox.Show("Payment Processed Successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error processing payment: " + ex.Message);
            }
        }

        private void PrintReceipt_Click(object sender, RoutedEventArgs e)
        {
            if (!_cart.Any()) return;
            PrintDialog pd = new PrintDialog();
            if (pd.ShowDialog() == true)
            {
                DrawingVisual visual = new DrawingVisual();
                using (DrawingContext dc = visual.RenderOpen())
                {
                    Typeface font = new Typeface("Courier New"); // Essential for thermal paper alignment
                    double y = 10;

                    dc.DrawText(GetText("VORA POS", 14, font, true), new Point(70, y)); y += 30;
                    dc.DrawText(GetText($"Customer: {cmbCustomers.Text}", 9, font), new Point(10, y)); y += 18;
                    dc.DrawText(GetText($"Date: {DateTime.Now:G}", 9, font), new Point(10, y)); y += 25;

                    dc.DrawText(GetText("--------------------------------", 10, font), new Point(10, y)); y += 15;

                    foreach (var item in _cart)
                    {
                        // Prints line items in USD
                        string line = $"{item.Quantity}x {item.ProductName.PadRight(15)} ${item.TotalPrice:N2}";
                        dc.DrawText(GetText(line, 9, font), new Point(10, y)); y += 18;
                    }

                    dc.DrawText(GetText("--------------------------------", 10, font), new Point(10, y)); y += 15;

                    decimal totalUSD = _cart.Sum(i => i.TotalPrice);
                    decimal totalLL = totalUSD * ExchangeRate;

                    // Prints dual totals at the bottom of the receipt
                    dc.DrawText(GetText($"TOTAL USD: ${totalUSD:N2}", 11, font, true), new Point(10, y)); y += 20;
                    dc.DrawText(GetText($"TOTAL L.L: {totalLL:N0} LL", 11, font, true), new Point(10, y));
                }
                pd.PrintVisual(visual, "Receipt");
            }
        }

        private FormattedText GetText(string t, double s, Typeface f, bool bold = false)
        {
            var brush = Brushes.Black;
            var weight = bold ? FontWeights.Bold : FontWeights.Normal;

            var formattedText = new FormattedText(t, System.Globalization.CultureInfo.CurrentCulture, FlowDirection.LeftToRight, f, s, brush, 1.0);
            formattedText.SetFontWeight(weight);

            return formattedText;
        }

        private void lstSearchSuggestions_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstSearchSuggestions.SelectedItem is SearchSuggestion sug)
            {
                if (sug.OriginalItem is Product p) AddToCart(p.ProductID, p.ProductName, p.SalePrice, false);
                else if (sug.OriginalItem is Service s) AddToCart(s.ServiceID, s.ServiceName, s.Price, true);
                txtSearch.Clear();
            }
        }

        private void ProductTile_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is Product p)
                AddToCart(p.ProductID, p.ProductName, p.SalePrice, false);
        }

        private void ServiceTile_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is Service s)
                AddToCart(s.ServiceID, s.ServiceName, s.Price, true);
        }
    }

    public class SearchSuggestion
    {
        public string Name { get; set; } = string.Empty;
        public object OriginalItem { get; set; } = new object();
    }

    // --- Updated CartItem to handle Lebanese Lira logic ---
    public class CartItem : INotifyPropertyChanged
    {
        public int ItemID { get; set; }
        public required string ProductName { get; set; }
        public decimal Price { get; set; } // Native USD
        public bool IsService { get; set; }

        // This receives the rate from the main window when the item is added
        public decimal ExchangeRate { get; set; } = 89500m;

        private int _quantity;
        public int Quantity
        {
            get => _quantity;
            set
            {
                _quantity = value;
                OnPropertyChanged(nameof(Quantity));
                OnPropertyChanged(nameof(TotalPrice));
                OnPropertyChanged(nameof(TotalPriceLL));
            }
        }

        public decimal TotalPrice => Price * Quantity;
        public decimal TotalPriceLL => TotalPrice * ExchangeRate;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string n) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }
}