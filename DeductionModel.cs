using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayRollAttendanceSystem.Model
{
    public class DeductionModel
    {
        public string DductionID { get; set; }
        public string PayrollID { get; set; }
        public string DductType { get; set; }
        public string Amount { get; set; }

    }
}
