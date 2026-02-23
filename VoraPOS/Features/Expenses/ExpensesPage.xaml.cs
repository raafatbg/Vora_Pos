using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using VoraPOS.Core.helpers;
using VoraPOS.Core.models;

namespace VoraPOS.Features.Expenses
{
    public partial class ExpensesPage : Page
    {
        // Define exchange rate for UI calculations
        private readonly decimal ExchangeRate = 89500m;

        public ExpensesPage()
        {
            InitializeComponent();
            LoadExpenses();
        }

        private void LoadExpenses()
        {
            try
            {
                // Querying your dbo.Expenses table
                string sql = "SELECT * FROM dbo.Expenses ORDER BY ExpenseDate DESC";
                var expenses = DatabaseHelper.LoadData<Expense>(sql);
                dgExpenses.ItemsSource = expenses;

                // Calculate Totals for the Header (Current Month)
                // Since the database stores expenses in L.L., the sum is natively in L.L.
                decimal totalLL = expenses.Where(e => e.ExpenseDate.Month == DateTime.Now.Month).Sum(e => e.Amount);

                // Convert to USD for the secondary label
                decimal totalUSD = totalLL / ExchangeRate;

                // Update UI Labels
                lblTotalExpensesLL.Text = $"{totalLL:N0} L.L.";
                lblTotalExpensesUSD.Text = $"${totalUSD:N2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading expenses: " + ex.Message);
            }
        }

        private void AddExpense_Click(object sender, RoutedEventArgs e)
        {
            AddExpenseWindow win = new AddExpenseWindow();
            if (win.ShowDialog() == true)
            {
                LoadExpenses(); // Refresh the list after saving
            }
        }

        private void dtFilter_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dtFilter.SelectedDate.HasValue)
            {
                DateTime date = dtFilter.SelectedDate.Value;
                string sql = "SELECT * FROM dbo.Expenses WHERE CAST(ExpenseDate AS DATE) = @TargetDate";
                dgExpenses.ItemsSource = DatabaseHelper.LoadData<Expense>(sql, new { TargetDate = date });
            }
            else
            {
                // If the filter is cleared, reload all expenses
                LoadExpenses();
            }
        }
    }
}