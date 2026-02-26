using PayRollAttendanceSystem.Utils;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayRollAttendanceSystem.Model
{
    public class EmployeeModel
    {
        public string EmpID { get; set; }
        public string FName { get; set; }      
        public string MName { get; set; }     
        public string LName { get; set; }      
        public int Age { get; set; }          
        public string Gender { get; set; }    
        public string Email { get; set; }    
        public string ContNo { get; set; }  
        public string Password { get; set; }   
        public string Role { get; set; }       
        public string Position { get; set; }    
        public byte[] Image { get; set; }      
        public Image ImageX { get; set; }
        public string Bank { get; set; }

    }
}
