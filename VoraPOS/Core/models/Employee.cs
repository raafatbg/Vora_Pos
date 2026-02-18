using System;
using System.Collections.Generic;
using System.Text;

namespace VoraPOS.Core.models
{
    public class Employee
    {
        public int EmployeeID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string UserRole { get; set; } = "Cashier";
        public string PinCode { get; set; } = string.Empty;
    }

    public class Schedule
    {
        public int ScheduleID { get; set; }
        public int EmployeeID { get; set; }
        public DateTime WorkDate { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
    }
}
