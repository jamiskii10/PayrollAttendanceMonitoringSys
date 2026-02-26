using Microsoft.Reporting.Map.WebForms.BingMaps;
using PayRollAttendanceSystem.Data;
using PayRollAttendanceSystem.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PayRollAttendanceSystem.Client
{
    public partial class DTRClient : Form
    {
        private DTRSource source;
        private DataTable dt;
        private EmployeeModel user;
        public DTRClient(EmployeeModel user)
        {
            InitializeComponent();
            this.source = new DTRSource();
            this.dt = new DataTable();
            this.user = user;
            pickStart.Value = DateTime.Now;
            pickEnd.Value = DateTime.Now;
            btnApply.Tag = "Today";
            loadDtr(pickStart.Value, pickEnd.Value,user.EmpID);
        }

        public void loadDtr(DateTime start, DateTime end, string keyword)
        {
            dt.Clear();
            dt = source.getEmployeeDTR(start.ToString("yyyy-MM-dd"), end.ToString("yyyy-MM-dd"), keyword);
            dgvAM.Rows.Clear();
            dgvPM.Rows.Clear();
            if (dt != null && dt.Rows.Count > 0)
            {

                int i = 1;
                foreach (DataRow dr in dt.Rows)
                {
                    dgvAM.Rows.Add(i, dr["EmpID"].ToString(), $"{dr["LName"]}, {dr["FName"]} {dr["MName"]}", dr["TimeInAM"].ToString(), dr["TimeOutAM"].ToString(), dr["RemarkAM"].ToString());
                    dgvPM.Rows.Add(i, dr["EmpID"].ToString(), $"{dr["LName"]}, {dr["FName"]} {dr["MName"]}", dr["TimeInPM"].ToString(), dr["TimeOutPM"].ToString(), dr["RemarkPM"].ToString());
                    i++;
                }
            }

        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (btnApply.Tag.Equals("Today"))
            {
                loadDtr(pickStart.Value, pickEnd.Value, user.EmpID);
                btnApply.Tag = "Reset";
                btnApply.Text = "Reset";
            }
            else
            {
                pickStart.Value = DateTime.Now;
                pickEnd.Value = DateTime.Now;
                loadDtr(pickStart.Value, pickEnd.Value, user.EmpID);
                btnApply.Tag = "Today";
                btnApply.Text = "Apply";
            }
        }
    }
}
