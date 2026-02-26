using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayRollAttendanceSystem.Model
{
    public class AllowanceModel
    {
        public string AllowanceID { get; set; }
        public string PayAllowanceID { get; set; }
        public string Type { get; set; }
        public decimal Amount { get; set; }
    }
}
