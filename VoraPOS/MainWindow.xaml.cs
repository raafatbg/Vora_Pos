using System;
using System.Windows;
using System.Windows.Input;
using VoraPOS.Core.models;
using VoraPOS.Features.Login;
using VoraPOS.Features;
using VoraPOS.Features.Dashboard;
using VoraPOS.Features.Expenses;    // Added for ExpensesPage
using VoraPOS.Features.Reports;     // Added for ReportsPage
using VoraPOS.Features.Employee;    // Added for Employee Page
using VoraPOS.Features.Services;    // Added for ServicesPage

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

            // Display logged-in user or default to your name
            lblUserName.Text = App.CurrentUser?.Username ?? "Salman";

            // Permission check: Collapses the button if not an Admin
            if (App.CurrentUser?.UserRole != "Admin")
            {
                btnReports.Visibility = Visibility.Collapsed;
            }

            // DEFAULT PAGE
            lblPageTitle.Text = "Dashboard";
            MainFrame.Navigate(new DashboardPage());
        }

        // --- Window Controls ---
        private void Close_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();
        private void Minimize_Click(object sender, RoutedEventArgs e) => this.WindowState = WindowState.Minimized;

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

        // --- Navigation Hooks ---

        private void NavDashboard_Click(object sender, RoutedEventArgs e)
        {
            lblPageTitle.Text = "Dashboard Overview";
            MainFrame.Navigate(new DashboardPage());
        }

        private void NavSales_Click(object sender, RoutedEventArgs e)
        {
            lblPageTitle.Text = "Point of Sale";
            MainFrame.Navigate(new Features.Sales.SalePage());
        }

        private void NavInventory_Click(object sender, RoutedEventArgs e)
        {
            lblPageTitle.Text = "Inventory Management";
            MainFrame.Navigate(new InventoryPage());
        }

        private void NavServices_Click(object sender, RoutedEventArgs e)
        {
            lblPageTitle.Text = "Menu & Services";
            MainFrame.Navigate(new ServicesPage()); // Hooked up
        }

        private void NavExpenses_Click(object sender, RoutedEventArgs e)
        {
            lblPageTitle.Text = "Expense Tracking";
            MainFrame.Navigate(new ExpensesPage()); // Hooked up
        }

        private void NavReports_Click(object sender, RoutedEventArgs e)
        {
            lblPageTitle.Text = "Daily Business Reports";
            MainFrame.Navigate(new ReportsPage()); // Hooked up
        }

        private void NavEmployee_Click(object sender, RoutedEventArgs e)
        {
            lblPageTitle.Text = "Staff Attendance";
            MainFrame.Navigate(new Features.Employee.Employee()); // Hooked up to Features.Employee.Employee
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