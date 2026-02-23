using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using VoraPOS.Core.helpers;
using VoraPOS.Core.models;

namespace VoraPOS.Features.Services
{
    public partial class ServicesPage : Page
    {
        private List<Service> _allServices = new List<Service>();

        public ServicesPage()
        {
            InitializeComponent();
            LoadServices();
        }

        private void LoadServices()
        {
            try
            {
                // Loading services from SQL Server
                string sql = "SELECT * FROM dbo.Services ORDER BY ServiceName ASC";
                _allServices = DatabaseHelper.LoadData<Service>(sql);

                ServicesGrid.ItemsSource = _allServices;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading services: {ex.Message}", "Database Error");
            }
        }

        private void AddService_Click(object sender, RoutedEventArgs e)
        {
            // Launches the premium window you created
            NewServiceWindow win = new NewServiceWindow();
            if (win.ShowDialog() == true)
            {
                LoadServices(); // Refresh grid after adding
            }
        }

        private void EditService_Click(object sender, RoutedEventArgs e)
        {
            // Identifies the clicked service in the grid
            if (ServicesGrid.SelectedItem is Service selectedService)
            {
                EditServiceWindow editWin = new EditServiceWindow(selectedService);
                if (editWin.ShowDialog() == true)
                {
                    LoadServices(); // Refresh grid after SQL update
                }
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string filter = SearchBox.Text.ToLower().Trim();

            if (string.IsNullOrEmpty(filter))
            {
                ServicesGrid.ItemsSource = _allServices;
            }
            else
            {
                // Real-time filtering for your MSI Thin GF63
                ServicesGrid.ItemsSource = _allServices
                    .Where(s => s.ServiceName.ToLower().Contains(filter))
                    .ToList();
            }
        }
    }
}