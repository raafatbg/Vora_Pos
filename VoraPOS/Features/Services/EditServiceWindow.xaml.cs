using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using VoraPOS.Core.helpers;
using VoraPOS.Core.models;

namespace VoraPOS.Features.Services
{
    public partial class EditServiceWindow : Window
    {
        private Service _service;

        public EditServiceWindow(Service serviceToEdit)
        {
            InitializeComponent();
            _service = serviceToEdit;
            PopulateFields();
        }

        private void PopulateFields()
        {
            // Fills the UI with current service data
            ServiceNameInput.Text = _service.ServiceName;
            ServicePriceInput.Text = _service.Price.ToString("F2");
        }

        private void UpdateService_Click(object sender, RoutedEventArgs e)
        {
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
                // Update logic targeting the specific ServiceID in SQL Server
                string sql = @"UPDATE dbo.Services SET 
                               ServiceName = @ServiceName, 
                               Price = @Price 
                               WHERE ServiceID = @ServiceID";

                var parameters = new
                {
                    ServiceName = ServiceNameInput.Text.Trim(),
                    Price = price,
                    ServiceID = _service.ServiceID
                };

                DatabaseHelper.Execute(sql, parameters);

                this.DialogResult = true; // Refresh the ServicesPage
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => this.Close();

        private void PriceInput_PreviewTextInput(object sender, TextCompositionEventArgs e) =>
            e.Handled = new Regex("[^0-9.]+").IsMatch(e.Text);

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed) this.DragMove();
        }
    }
}