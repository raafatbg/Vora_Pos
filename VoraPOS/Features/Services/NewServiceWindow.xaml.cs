using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using VoraPOS.Core.helpers;
using VoraPOS.Core.models;

namespace VoraPOS.Features.Services
{
    public partial class NewServiceWindow : Window
    {
        public NewServiceWindow()
        {
            InitializeComponent();
        }

        private void SaveService_Click(object sender, RoutedEventArgs e)
        {
            // 1. Validation
            if (string.IsNullOrWhiteSpace(ServiceNameInput.Text))
            {
                MessageBox.Show("Please enter a service name.");
                return;
            }

            if (!decimal.TryParse(ServicePriceInput.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Please enter a valid price.");
                return;
            }

            try
            {
                // 2. Create Model
                var service = new Service
                {
                    ServiceName = ServiceNameInput.Text.Trim(),
                    Price = price
                    // Add Description to your model if you want to save it to SQL
                };

                // 3. Save to SQL Server
                string sql = "INSERT INTO dbo.Services (ServiceName, Price) VALUES (@ServiceName, @Price)";
                DatabaseHelper.Execute(sql, service);

                MessageBox.Show("Service added successfully!");
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => this.Close();

        // Prevent invalid characters in price field
        private void PriceInput_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9.]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        // Allow dragging window
        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            if (e.ButtonState == MouseButtonState.Pressed) this.DragMove();
        }
    }
}