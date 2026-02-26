using PayRollAttendanceSystem.Model;
using PayRollAttendanceSystem.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayRollAttendanceSystem.Data.Salary
{
    public class SalarySource
    {
        private DBHelper dbHelper;
        private List<SqlParameter> sqlParameters;
        public SalarySource()
        {
            this.dbHelper = new DBHelper(RandomUtils.getConnectionString());
            this.sqlParameters = new List<SqlParameter>();
        }


        public bool addSalaryToEmployee(SalaryModel model)
        {
            try
            {
                string query = "insert into Salary(EmpID,Basic,Bonus) values (@empId,@basic,@bonus);";

                sqlParameters.Clear();
                sqlParameters.Add(dbHelper.toSQLParam("empId", model.EmpID));
                sqlParameters.Add(dbHelper.toSQLParam("basic", model.Basic));
                sqlParameters.Add(dbHelper.toSQLParam("bonus", model.Bonus));


                return dbHelper.ExecuteNonQuery(query, sqlParameters.ToArray());
            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);
                return false;
            }
        }

        public bool updateSalaryToEmployee(SalaryModel model)
        {
            try
            {
                string query = "update Salary set Basic = @basic, Bonus = @bonus where SalaryID = @salaryId;";

                sqlParameters.Clear();
                sqlParameters.Add(dbHelper.toSQLParam("salaryId", model.SalaryID));
                sqlParameters.Add(dbHelper.toSQLParam("basic", model.Basic));
                sqlParameters.Add(dbHelper.toSQLParam("bonus", model.Bonus));


                return dbHelper.ExecuteNonQuery(query, sqlParameters.ToArray());
            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);
                return false;
            }
        }

        public bool removeSalaryToEmployee(string salaryId)
        {
            try
            {
                string query = "delete from Salary where SalaryID = @salaryId;";

                sqlParameters.Clear();
                sqlParameters.Add(dbHelper.toSQLParam("salaryId", salaryId));
              

                return dbHelper.ExecuteNonQuery(query, sqlParameters.ToArray());
            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);
                return false;
            }
        }





        public DataTable getSalaries(string keyword)
        {
            try
            {
                string query = $"select e.*, s.*, (select sum(Amount) from Deductory) as Deductions, (s.basic - (select sum(Amount) from Deductory)) as Net from Employee e join Salary s on s.EmpID = e.EmpID where e.EmpID like '%{keyword}%' or e.LName like '%{keyword}%' or e.FName like '%{keyword}%' or e.MName like '%{keyword}%';";
               
                sqlParameters.Clear();
                sqlParameters.Add(dbHelper.toSQLParam("keyword", keyword));
                return dbHelper.ExecuteQuery(query, sqlParameters.ToArray());

            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);
                return null;
            }
        }

        public DataTable getEmployeeNotExistInSalary()
        {
            try
            {
                string query = "SELECT e.*FROM Employee e LEFT JOIN Salary s ON e.EmpID = s.EmpID WHERE s.EmpID IS NULL;";
                return dbHelper.ExecuteQuery(query);

            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);
                return null;
            }
        }





    }
}
