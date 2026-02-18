using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Windows;
using System.Windows.Input;
using VoraPOS.Core.helpers;
using VoraPOS.Core.models;

namespace VoraPOS.Features.Login
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();

            this.MouseDown += (s, e) =>
            {
                if (e.LeftButton == MouseButtonState.Pressed)
                    DragMove();
            };
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string user = txtUsername.Text;
            string pass = txtPassword.Password;

            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
            {
                lblError.Text = "Fields cannot be empty";
                lblError.Visibility = Visibility.Visible;
                return;
            }

            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    string sql = "SELECT * FROM Users WHERE Username = @u AND PasswordHash = @p AND IsActive = 1";
                    var validUser = connection.QueryFirstOrDefault<User>(sql, new { u = user, p = pass });

                    if (validUser != null)
                    {
                        App.CurrentUser = validUser;
                        MainWindow main = new MainWindow();
                        main.Show();
                        this.Close();
                    }
                    else
                    {
                        lblError.Text = "Invalid Username or Password";
                        lblError.Visibility = Visibility.Visible;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}