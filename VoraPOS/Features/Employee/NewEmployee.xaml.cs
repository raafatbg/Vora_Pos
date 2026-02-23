using System.Windows;
using System.Windows.Controls;
using VoraPOS.Core.models; // Ensure this matches your model namespace

namespace VoraPOS.Features.Employee
{
    public partial class AddEmployeeWindow : Window
    {
        // This property allows the main page to grab the data after the window closes
        public VoraPOS.Core.models.Employee NewEmployee { get; private set; }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        public AddEmployeeWindow()
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        {
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Validation: Ensure name is provided and PIN is 4 digits
            if (string.IsNullOrWhiteSpace(NameInput.Text) || PinInput.Text.Length < 4)
            {
                MessageBox.Show("Please enter a full name and a 4-digit PIN.");
                return;
            }

            // Map inputs to your Employee model
            NewEmployee = new VoraPOS.Core.models.Employee
            {
                FullName = NameInput.Text.Trim(),
                UserRole = (RoleDropdown.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Cashier",
                PinCode = PinInput.Text
            };

            this.DialogResult = true; // Signals that the user clicked Save
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}