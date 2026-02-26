using AntdUI;
using Microsoft.Reporting.Map.WebForms.BingMaps;
using PayRollAttendanceSystem.Admin_Controls;
using PayRollAttendanceSystem.Data;
using PayRollAttendanceSystem.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media;

namespace PayRollAttendanceSystem.Client
{
    public partial class PayrollClient : Form
    {
        private PayrollSource source;
        private DataTable dt;
        private string month;
        private string year;
        string[] months = new string[]
              {
            "January", "February", "March", "April", "May", "June",
            "July", "August", "September", "October", "November", "December"
              };

        private EmployeeModel user;

        public PayrollClient(EmployeeModel user)
        {
            InitializeComponent();


            this.source = new PayrollSource();
            this.dt = new DataTable();
            this.user = user;

            month = DateTime.Now.ToString("MMMM");
            year = DateTime.Now.ToString("yyyy");
            loadPayroll();

            populateSelectMonth();
            populateSelectYear();
        }


        private void loadPayroll()
        {
            dt.Clear();
            dt = source.getPayroll(month, int.Parse(year), user.EmpID,"");
            dataGridView1.Rows.Clear();
            if (dt.Rows.Count > 0)
            {
                int i = 1;
                foreach (DataRow row in dt.Rows)
                {

                    string empID = row["EmpID"].ToString();
                    string payrollID = row["PayrollID"].ToString();
                    string name = $"{row["FName"]} {row["MName"]} {row["LName"]}";
                    string payPeriod = $"{row["PayPeriodStart"]} to {row["PayPeriodEnd"]}";
                    string totalAllowance = row["TotalAllowance"].ToString();
                    string totalDeduction = row["TotalDeduction"].ToString();
                    string dailyRate = row["DailyRate"].ToString();
                    string daysRendered = row["DaysRendered"].ToString();
                    string halfDay = row["NoHalfDays"].ToString();
                    string netSalary = row["NetSalary"].ToString();
                    string gross = row["Gross"].ToString();
                    string payDate = DateTime.Parse(row["PayDate"].ToString()).ToShortDateString();
                    string otPay = row["OTPay"].ToString();
                    string bonus = row["Bonus"].ToString();
                    string basic = row["Basic"].ToString();

                    dataGridView1.Rows.Add(i, empID, name, payrollID, payPeriod, totalAllowance, totalDeduction, dailyRate, daysRendered, halfDay, otPay, bonus, gross, netSalary, basic, payDate);

                               
                }

            }

        }
        void populateSelectYear()
        {
            DataTable x = source.getAllPayrollYears();
            if (x.Rows.Count > 0)
            {
                foreach (DataRow dr in x.Rows)
                {
                    cbYear.Items.Add(dr["Year"].ToString());
                }
                cbYear.Text = year;
            }
        }

        void populateSelectMonth()
        {

            foreach (var month in months)
            {
                cbMonth.Items.Add(month);
            }
            cbMonth.Text = month;
        }

        private void cbMonth_SelectedIndexChanged(object sender, AntdUI.IntEventArgs e)
        {
            month = cbMonth.Text;
            loadPayroll();
        }

        private void cbYear_SelectedIndexChanged(object sender, AntdUI.IntEventArgs e)
        {
            year = cbYear.Text;
            loadPayroll();
        }
    }
}
