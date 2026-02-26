using PayRollAttendanceSystem.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PayRollAttendanceSystem.Data
{
    public class PayrollSource
    {
        private DBHelper dbHelper;
        private List<SqlParameter> sqlParameters;

        public PayrollSource()
        {
            dbHelper = new DBHelper(RandomUtils.getConnectionString());
            sqlParameters = new List<SqlParameter>();
        }

        public bool generatePayroll(string empId, DateTime start, DateTime end, bool deduction, bool allowance)
        {
            try
            {
                string query = "EXEC InsertPayroll @empID,@start,@end,@enableDeduction,@enableAllowance";

                sqlParameters.Clear();
                sqlParameters.Add(dbHelper.toSQLParam("empID", empId));
                sqlParameters.Add(dbHelper.toSQLParam("start", start));
                sqlParameters.Add(dbHelper.toSQLParam("end", end));
                sqlParameters.Add(dbHelper.toSQLParam("enableDeduction", deduction.ToString()));
                sqlParameters.Add(dbHelper.toSQLParam("enableAllowance", allowance.ToString()));


                return dbHelper.ExecuteNonQuery(query,sqlParameters.ToArray());
            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);
                return false;
            }
        }
        

        public DataTable getPayroll(string month, int year, string keyword, string payPeriod)
        {
            try
            {
                string mon = month == "All" ? "" : month;

                string query = "exec dbo.filterPayroll @empId,@month,@year,@keyword,@payPeriod";

                sqlParameters.Clear();
                sqlParameters.Add(dbHelper.toSQLParam("empId", ""));
                sqlParameters.Add(dbHelper.toSQLParam("month", mon));
                sqlParameters.Add(dbHelper.toSQLParam("year", year));
                sqlParameters.Add(dbHelper.toSQLParam("keyword", keyword));
                sqlParameters.Add(dbHelper.toSQLParam("payPeriod", payPeriod));

                return dbHelper.ExecuteQuery(query, sqlParameters.ToArray());
            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);
                return null;
            }
        }

        public DataTable getAllPayrollYears()
        {
            try
            {
                string query = "select distinct DATEPART(yyyy, PayDate) Year from Payroll order by DATEPART(yyyy, PayDate) desc;";

                return dbHelper.ExecuteQuery(query);
            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);
                return null;
            }
        }

        public DataTable getPayrollDeductions(string payrollID)
        {
            try
            {
                string query = $"select pd.*,d.DductType Type from Payroll_Deduct pd, Deductory d where pd.DductionID = d.DductionID and pd.PayrollID = '{payrollID}';";

                return dbHelper.ExecuteQuery(query);
            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);
                return null;
            }
        }


        public DataTable getPayrollAllowance(string payrollID)
        {
            try
            {
                string query = $"select pa.*, a.Type from Payroll_Allowance pa, Allowance a where pa.AllowanceID = a.AllowanceID and pa.PayrollID = '{payrollID}';";
                return dbHelper.ExecuteQuery(query);
            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);
                return null;
            }
        }

        public DataTable getPayrollSalary(string payrollID)
        {
            try
            {
                string query = $"select ps.* from Payroll_Salary ps, Salary s where ps.SalaryID = s.SalaryID and ps.PayrollID  = '{payrollID}'";

                return dbHelper.ExecuteQuery(query);
            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);
                return null;
            }
        }

        public bool checkPayrollIsReady(string dateStart, string dateEnd)
        {

            try
            {
                string query = $"exec dbo.checkPayrollStored @start,@end";
                sqlParameters.Clear();
                sqlParameters.Add(dbHelper.toSQLParam("start", dateStart));
                sqlParameters.Add(dbHelper.toSQLParam("end", dateEnd));

                return dbHelper.ExecuteNonQuery(query,sqlParameters.ToArray());
            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);
                return false;
            }
        }

    }
}
