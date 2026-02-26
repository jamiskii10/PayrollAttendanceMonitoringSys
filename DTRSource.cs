using PayRollAttendanceSystem.Model;
using PayRollAttendanceSystem.Utils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PayRollAttendanceSystem.Data
{
    public class DTRSource
    {
        private DBHelper dbHelper;
        private List<SqlParameter> sqlParameters;

        public DTRSource()
        {
            this.dbHelper = new DBHelper(RandomUtils.getConnectionString());
            this.sqlParameters = new List<SqlParameter>();
        }


        public DataTable getEmployeeDTR(string dateStart, string dateEnd, string keyword)
        {
            try
            {
                string query = @"SELECT e.*,d.* FROM DTR d INNER JOIN Employee e ON d.EmpID = e.EmpID WHERE d.Date BETWEEN @dateStart AND @dateEnd AND (e.EmpID LIKE @keyword OR e.LName LIKE @keyword OR e.FName LIKE @keyword OR e.MName LIKE @keyword) ORDER BY e.EmpID;";

                sqlParameters.Clear();
                sqlParameters.Add(dbHelper.toSQLParam("keyword", $"%{keyword}%"));
                sqlParameters.Add(dbHelper.toSQLParam("dateStart", dateStart));
                sqlParameters.Add(dbHelper.toSQLParam("dateEnd", dateEnd));

                return dbHelper.ExecuteQuery(query, sqlParameters.ToArray());

            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);
                return null;
            }
        }

        public bool employeeTimein(string empID, string protocol)
        {
            try
            {
                string query = "exec dbo.TimeInOut @empId,@protocol";

                sqlParameters.Clear();
                sqlParameters.Add(dbHelper.toSQLParam("empId", empID));
                sqlParameters.Add(dbHelper.toSQLParam("protocol", protocol));

                return dbHelper.ExecuteNonQuery(query, sqlParameters.ToArray());

            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);
                return false;
            }

        }

        public void checkEmployeeExist(string empID, Action<bool,EmployeeModel> callback)
        {
            try
            {
                string query = $"select * from Employee where EmpID = '{empID}'";
                DataTable dt = dbHelper.ExecuteQuery(query);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    string role = row["role"].ToString();
                    var user = new EmployeeModel();
                    user.EmpID = row["EmpID"].ToString();
                    user.FName = row["FName"].ToString();
                    user.MName = row["MName"].ToString();
                    user.LName = row["LName"].ToString();

                    user.Age = row.Field<int?>("Age") ?? 0;

                    user.Gender = row["Gender"].ToString();
                    user.Email = row["Email"].ToString();
                    user.ContNo = row["ContNo"].ToString();
                    user.Password = row["Password"].ToString();
                    user.Role = row["Role"].ToString();
                    user.Position = row["Position"].ToString();

                    callback(true,user);
                }
                else
                {
                    callback(false,null);
                }
            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);
            }
        }
    }
}
