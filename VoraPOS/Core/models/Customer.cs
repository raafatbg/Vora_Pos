using System;
using System.Collections.Generic;
using System.Text;

namespace VoraPOS.Core.models
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public string FullName { get; set; } = "Guest";
        public string? PhoneNumber { get; set; }
        public DateTime DateJoined { get; set; } = DateTime.Now;
    }
}
