using System;
using System.Windows;
using System.Windows.Input;
using VoraPOS.Core.models;
using VoraPOS.Features.Login;
using VoraPOS.Features;
using VoraPOS.Features.Dashboard; // Added this to access DashboardPage

namespace VoraPOS
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            this.MouseDown += (s, e) =>
            {
                if (e.LeftButton == MouseButtonState.Pressed)
                    DragMove();
            };

            // Display the logged-in user's name
            lblUserName.Text = App.CurrentUser?.Username ?? "Salman";

            // Permission check: Hide Reports if the user is not an Admin
            if (App.CurrentUser?.UserRole != "Admin")
            {
                btnReports.Visibility = Visibility.Collapsed;
            }

            // LOAD DASHBOARD BY DEFAULT
            lblPageTitle.Text = "Dashboard";
            MainFrame.Navigate(new DashboardPage());
        }

        // --- Window Controls ---

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void Minimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void Maximize_Click(object sender, RoutedEventArgs e)
        {
            if (this.WindowState == WindowState.Maximized)
            {
                this.WindowState = WindowState.Normal;
                btnMaximize.Content = "";
            }
            else
            {
                this.WindowState = WindowState.Maximized;
                btnMaximize.Content = "";
            }
        }

        // --- Navigation Methods ---

        // Added Dashboard Navigation
        private void NavDashboard_Click(object sender, RoutedEventArgs e)
        {
            lblPageTitle.Text = "Dashboard";
            MainFrame.Navigate(new DashboardPage());
        }

        private void NavSales_Click(object sender, RoutedEventArgs e)
        {
            lblPageTitle.Text = "POS / Sales";
            // MainFrame.Navigate(new Pages.SalesPage());
        }

        private void NavInventory_Click(object sender, RoutedEventArgs e)
        {
            lblPageTitle.Text = "Inventory Management";
            MainFrame.Navigate(new Features.InventoryPage());
        }

        private void NavServices_Click(object sender, RoutedEventArgs e)
        {
            lblPageTitle.Text = "Services & Add-ons";
            // MainFrame.Navigate(new Pages.ServicesPage());
        }

        private void NavExpenses_Click(object sender, RoutedEventArgs e)
        {
            lblPageTitle.Text = "Expense Tracking";
            // MainFrame.Navigate(new Pages.ExpensesPage());
        }

        private void NavReports_Click(object sender, RoutedEventArgs e)
        {
            lblPageTitle.Text = "Daily Reports";
            // MainFrame.Navigate(new Pages.ReportsPage());
        }

        private void NavEmployee_Click(object sender, RoutedEventArgs e)
        {
            lblPageTitle.Text = "Employee Schedule";
            // MainFrame.Navigate(new Pages.EmployeePage());
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }
    }
}