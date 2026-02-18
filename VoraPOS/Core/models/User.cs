using System;
using System.Collections.Generic;
using System.Text;

namespace VoraPOS.Core.models
{
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; } = string.Empty;

        // In a real app, we store the hash, not the plain password
        public string PasswordHash { get; set; } = string.Empty;

        // Roles: "Admin", "Cashier", "Manager"
        public string UserRole { get; set; } = "Cashier";

        public bool IsActive { get; set; } = true;

        // Helper property to check if the user has full access
        public bool IsAdmin => UserRole.Equals("Admin", StringComparison.OrdinalIgnoreCase);
    }
}
