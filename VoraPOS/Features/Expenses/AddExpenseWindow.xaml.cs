using System;
using System.Windows;
using System.Windows.Controls;
using VoraPOS.Core.helpers; // Required to talk to the database
using VoraPOS.Core.models;

namespace VoraPOS.Features.Expenses
{
    public partial class AddExpenseWindow : Window
    {
        public Expense? CreatedExpense { get; private set; }

        public AddExpenseWindow()
        {
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Make sure they enter a valid positive number
            if (!decimal.TryParse(AmountInput.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid amount in L.L.", "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            CreatedExpense = new Expense
            {
                Category = (CategoryDropdown.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "General",
                Amount = amount, // Native L.L. as typed by the user
                Description = DescInput.Text.Trim(),
                ExpenseDate = DateTime.Now // Automatically sets today's date
            };

            try
            {
                // --- THE FIX: Save the expense to the SQL Database! ---
                string sql = @"INSERT INTO dbo.Expenses (Category, Amount, Description, ExpenseDate) 
                               VALUES (@Category, @Amount, @Description, @ExpenseDate)";

                DatabaseHelper.Execute(sql, CreatedExpense);

                // Close the window and tell the parent page to refresh the grid
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving expense to database: " + ex.Message, "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}