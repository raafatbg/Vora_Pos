using System;
using System.Windows;
using System.Windows.Controls;
using VoraPOS.Core.helpers;
using VoraPOS.Core.models;

namespace VoraPOS.Features.Employee
{
    public partial class Employee : Page
    {
        public Employee()
        {
            InitializeComponent();
            LoadEmployees();
        }

        // 1. Load the Staff List from dbo.Employees
        private void LoadEmployees()
        {
            try
            {
                string sql = "SELECT * FROM dbo.Employees";
                lstEmployees.ItemsSource = DatabaseHelper.LoadData<VoraPOS.Core.models.Employee>(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading staff: " + ex.Message);
            }
        }

        // 2. Load Attendance History when a staff member is selected
        private void lstEmployees_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstEmployees.SelectedItem is VoraPOS.Core.models.Employee selected)
            {
                lblEmployeeName.Text = selected.FullName;
                LoadAttendanceHistory(selected.EmployeeID);
            }
        }

        private void LoadAttendanceHistory(int employeeId)
        {
            string sql = "SELECT * FROM dbo.Schedules WHERE EmployeeID = @EmpID ORDER BY WorkDate DESC";
            dgAttendance.ItemsSource = DatabaseHelper.LoadData<Schedule>(sql, new { EmpID = employeeId });
        }

        // 3. Open the AddEmployeeWindow
        private void AddEmployee_Click(object sender, RoutedEventArgs e)
        {
            AddEmployeeWindow win = new AddEmployeeWindow();
            if (win.ShowDialog() == true)
            {
                string sql = "INSERT INTO dbo.Employees (FullName, UserRole, PinCode) VALUES (@FullName, @UserRole, @PinCode)";
                DatabaseHelper.Execute(sql, win.NewEmployee);
                LoadEmployees();
            }
        }

        // 4. FIXED: Clock In Logic 
        private void ClockIn_Click(object sender, RoutedEventArgs e)
        {
            if (lstEmployees.SelectedItem is VoraPOS.Core.models.Employee selected)
            {
                // Check if they already clocked in today
                string checkSql = "SELECT COUNT(*) FROM dbo.Schedules WHERE EmployeeID = @Eid AND WorkDate = @Date";
                int alreadyClockedIn = DatabaseHelper.ExecuteScalar<int>(checkSql, new { Eid = selected.EmployeeID, Date = DateTime.Today });

                if (alreadyClockedIn > 0)
                {
                    MessageBox.Show($"{selected.FullName} has already clocked in for today.", "Action Blocked", MessageBoxButton.OK, MessageBoxImage.Information);
                    return; // Stop running code here
                }

                // If not, insert the new record
                string sql = "INSERT INTO dbo.Schedules (EmployeeID, WorkDate, StartTime) VALUES (@Eid, @Date, @Start)";
                DatabaseHelper.Execute(sql, new { Eid = selected.EmployeeID, Date = DateTime.Today, Start = DateTime.Now.TimeOfDay });

                LoadAttendanceHistory(selected.EmployeeID);
            }
            else
            {
                MessageBox.Show("Please select an employee first.");
            }
        }

        // 5. FIXED: Clock Out Logic 
        private void ClockOut_Click(object sender, RoutedEventArgs e)
        {
            if (lstEmployees.SelectedItem is VoraPOS.Core.models.Employee selected)
            {
                // First, check if they actually clocked in today
                string checkInSql = "SELECT COUNT(*) FROM dbo.Schedules WHERE EmployeeID = @Eid AND WorkDate = @Date";
                int hasClockedIn = DatabaseHelper.ExecuteScalar<int>(checkInSql, new { Eid = selected.EmployeeID, Date = DateTime.Today });

                if (hasClockedIn == 0)
                {
                    MessageBox.Show($"{selected.FullName} cannot clock out because they haven't clocked in today.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return; // Stop running code here
                }

                // Next, check if they already clocked out (EndTime is not null)
                string checkOutSql = "SELECT COUNT(*) FROM dbo.Schedules WHERE EmployeeID = @Eid AND WorkDate = @Date AND EndTime IS NOT NULL";
                int alreadyClockedOut = DatabaseHelper.ExecuteScalar<int>(checkOutSql, new { Eid = selected.EmployeeID, Date = DateTime.Today });

                if (alreadyClockedOut > 0)
                {
                    MessageBox.Show($"{selected.FullName} has already clocked out for today.", "Action Blocked", MessageBoxButton.OK, MessageBoxImage.Information);
                    return; // Stop running code here
                }

                // If they are clocked in and haven't clocked out yet, update the EndTime
                string sql = "UPDATE dbo.Schedules SET EndTime = @End WHERE EmployeeID = @Eid AND WorkDate = @Date";
                DatabaseHelper.Execute(sql, new { End = DateTime.Now.TimeOfDay, Eid = selected.EmployeeID, Date = DateTime.Today });

                LoadAttendanceHistory(selected.EmployeeID);
            }
            else
            {
                MessageBox.Show("Please select an employee first.");
            }
        }
    }
}