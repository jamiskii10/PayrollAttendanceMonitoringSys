using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayRollAttendanceSystem.Data.Salary
{
    public class SalaryModel
    {
        public string SalaryID { get; set; }       
        public string EmpID { get; set; }
        public string PaySalaryID { get; set; }
        public string PayrollID { get; set; }
        public decimal Basic { get; set; } = 0;
        public decimal Net { get; set; } = 0;
        public decimal OTPay { get; set; } = 0;
        public decimal Bonus { get; set; } = 0;


    }
}
