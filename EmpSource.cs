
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

namespace PayRollAttendanceSystem.Data.Employee
{
    public class EmpSource
    {
        private DBHelper dbHelper;
        private List<SqlParameter> sqlParameters;
        private string _empID = null;

        public EmpSource()
        {
            dbHelper = new DBHelper(RandomUtils.getConnectionString());
            sqlParameters = new List<SqlParameter>();
        }


        public bool addEmployee(EmployeeModel emp)
        {
            try
            {
                GenerateLetNum();

                string query = "EXEC InsertEmp @empID,@fname,@mname,@lname,@email,@contNo,@age,@bank,@gender,@position,@image;";

                while (!isEmpIdAvailable(_empID))
                {
                    GenerateLetNum();
                }


                Image img = Properties.Resources.businessman;
                if (emp.Gender == "Male")
                    img = Properties.Resources.businessman;
                else if (emp.Gender == "Female")
                    img = Properties.Resources.businesswoman;

                MemoryStream ms = new MemoryStream();
                img.Save(ms, img.RawFormat);




                sqlParameters.Clear();
                sqlParameters.Add(dbHelper.toSQLParam("empID", _empID));
                sqlParameters.Add(dbHelper.toSQLParam("fname", emp.FName));
                sqlParameters.Add(dbHelper.toSQLParam("mname", emp.MName));
                sqlParameters.Add(dbHelper.toSQLParam("lname", emp.LName));
                sqlParameters.Add(dbHelper.toSQLParam("email", emp.Email));
                sqlParameters.Add(dbHelper.toSQLParam("contNo", emp.ContNo));
                sqlParameters.Add(dbHelper.toSQLParam("age", emp.Age));
                sqlParameters.Add(dbHelper.toSQLParam("bank", emp.Bank));
                sqlParameters.Add(dbHelper.toSQLParam("gender", emp.Gender));
                sqlParameters.Add(dbHelper.toSQLParam("position", emp.Position));
                sqlParameters.Add(dbHelper.toSQLParam("image", ms.ToArray()));



                return dbHelper.ExecuteNonQuery(query, sqlParameters.ToArray());
            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);
                return false;
            }
        }


        public bool updateEmployee(EmployeeModel emp)
        {
            try
            {
                string query = "EXEC UpdateEmp @empID,@fname,@mname,@lname,@email,@contNo,@age,@bank,@gender,@position;";

                sqlParameters.Clear();
                sqlParameters.Add(dbHelper.toSQLParam("empID", emp.EmpID));
                sqlParameters.Add(dbHelper.toSQLParam("fname", emp.FName));
                sqlParameters.Add(dbHelper.toSQLParam("mname", emp.MName));
                sqlParameters.Add(dbHelper.toSQLParam("lname", emp.LName));
                sqlParameters.Add(dbHelper.toSQLParam("email", emp.Email));
                sqlParameters.Add(dbHelper.toSQLParam("contNo", emp.ContNo));
                sqlParameters.Add(dbHelper.toSQLParam("age", emp.Age));
                sqlParameters.Add(dbHelper.toSQLParam("bank", emp.Bank));
                sqlParameters.Add(dbHelper.toSQLParam("gender", emp.Gender));
                sqlParameters.Add(dbHelper.toSQLParam("position", emp.Position));



                return dbHelper.ExecuteNonQuery(query, sqlParameters.ToArray());
            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);
                return false;
            }
        }

        public bool removeEmployee(string empID)
        {
            try
            {
                string query = "delete from Employee where EmpID = @empID";
                sqlParameters.Clear();
                sqlParameters.Add(dbHelper.toSQLParam("empID", empID));

                return dbHelper.ExecuteNonQuery(query, sqlParameters.ToArray());
            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);
                return false;
            }
        }

        public bool updateEmployeeImage(string empID,Image image)
        {
            try
            {
                MemoryStream ms = new MemoryStream();
                image.Save(ms, image.RawFormat);

                string query = "update Employee set Image = @img where EmpID = @empID";
                sqlParameters.Clear();
                sqlParameters.Add(dbHelper.toSQLParam("empID", empID));
                sqlParameters.Add(dbHelper.toSQLParam("img", ms.ToArray()));

                return dbHelper.ExecuteNonQuery(query, sqlParameters.ToArray());
            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);
                return false;
            }
        }

        public bool updateEmployeePassword(string empID,string password)
        {
            try
            {                           
                string query = "update Employee set Password = @pass where EmpID = @empID";
                sqlParameters.Clear();
                sqlParameters.Add(dbHelper.toSQLParam("empID", empID));
                sqlParameters.Add(dbHelper.toSQLParam("pass", password));

                return dbHelper.ExecuteNonQuery(query, sqlParameters.ToArray());
            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);
                return false;
            }
        }

        public DataTable getEmployees(string keyword)
        {
            try
            {
                string query = "EXEC dbo.filterEmployee @keyword";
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



        private bool isEmpIdAvailable(string empID)
        {
            using (SqlConnection conn = new SqlConnection(RandomUtils.getConnectionString()))
            {
                try
                {
                    string query = "SELECT * FROM Employee WHERE EmpID = @empID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        cmd.Parameters.AddWithValue("@empID", empID);
                        SqlDataReader dr = cmd.ExecuteReader();
                        dr.Read();
                        if (!dr.HasRows)
                        {
                            return true;
                        }

                    }
                    return false;
                }
                catch
                {
                    throw;
                }

            }
        }


        private void GenerateLetNum()
        {
            Random rng = new Random();
            int value = rng.Next(100000);
            string num = value.ToString("00000");
            string lts = GenerateString(rng, 5);
            _empID = lts + num;
        }

        private char GenerateChar(Random rng)
        {
            // 'Z' + 1 because the range is exclusive
            return (char)(rng.Next('A', 'Z' + 1));
        }

        private string GenerateString(Random rng, int length)
        {
            char[] letters = new char[length];
            for (int i = 0; i < length; i++)
            {
                letters[i] = GenerateChar(rng);
            }
            return new string(letters);
        }








    }
}
