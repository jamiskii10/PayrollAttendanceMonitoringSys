using PayRollAttendanceSystem.Model;
using PayRollAttendanceSystem.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayRollAttendanceSystem.Data
{
    public class Auth
    {
        private DBHelper dbHelper;
        private List<SqlParameter> sqlParameters;        
        public Auth()
        {
            dbHelper = new DBHelper(RandomUtils.getConnectionString());
            sqlParameters = new List<SqlParameter>();
        }

        public void Login(string empID, string password,Action<bool,EmployeeModel> callback)
        {
            try
            {
                string query = @"select * from Employee where EmpID = @id and password = @pass;";
                sqlParameters.Clear();
                sqlParameters.Add(dbHelper.toSQLParam("id", empID));
                sqlParameters.Add(dbHelper.toSQLParam("pass", password));

                DataTable dt = dbHelper.ExecuteQuery(query, sqlParameters.ToArray());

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

                    if (row["Image"] != DBNull.Value)
                    {
                        var ms = new MemoryStream((byte[])row["Image"]);
                        user.ImageX = new Bitmap(ms);
                    }


                    user.Bank = row["Bank"].ToString();


                    if (role.Equals("ADMIN"))
                    {
                        callback(true,user);
                        
                    }
                    else
                    {
                        callback(false,user);                        
                    }
                }
                else
                {
                    throw new Exception("Incorrect credentials!");
                }                
            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);                
            }
        }        

    }
}
