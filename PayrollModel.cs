using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayRollAttendanceSystem.Model
{
    public class PayrollModel
    {
        public EmployeeModel Employee { get; set; }
        public string PayrollID { get; set; }
        public string PayPeriodStart { get; set; } 
        public string PayPeriodEnd { get; set;}
        public decimal TotalAllowance { get;set; }
        public decimal TotalDeduction { get; set; }
        public decimal DaysRendered { get; set; }
        public decimal DailyRate { get; set; }
        public decimal NoHalfDays { get; set; }
        public decimal NetSalary { get; set;}
        public decimal OTPay { get; set; }
        public decimal Bonus { get; set; }
        public decimal Gross { get; set; }
        public decimal Basic { get; set; }
        public string PayDate { get; set; }

        public string Name { get; set; }

    }
}
