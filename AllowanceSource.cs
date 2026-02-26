using PayRollAttendanceSystem.Model;
using PayRollAttendanceSystem.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayRollAttendanceSystem.Data
{
    public class AllowanceSource
    {
        private DBHelper dbHelper;
        private List<SqlParameter> sqlParameters;

        public AllowanceSource()
        {
            dbHelper = new DBHelper(RandomUtils.getConnectionString());
            sqlParameters = new List<SqlParameter>();
        }


        public bool addAllowance(AllowanceModel model)
        {
            try
            {
                string query = "insert into Allowance (Type,Amount) values (@type,@amount)";

                sqlParameters.Clear();
                sqlParameters.Add(dbHelper.toSQLParam("type", model.Type));
                sqlParameters.Add(dbHelper.toSQLParam("amount", model.Amount));


                return dbHelper.ExecuteNonQuery(query, sqlParameters.ToArray());
            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);
                return false;
            }
        }

        public bool updateAllowance(AllowanceModel model)
        {
            try
            {
                string query = "update Allowance set Type = @type, Amount = @amount where AllowanceID = @id;";

                sqlParameters.Clear();
                sqlParameters.Add(dbHelper.toSQLParam("id", int.Parse(model.AllowanceID)));
                sqlParameters.Add(dbHelper.toSQLParam("type", model.Type));
                sqlParameters.Add(dbHelper.toSQLParam("amount", model.Amount));


                return dbHelper.ExecuteNonQuery(query, sqlParameters.ToArray());
            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);
                return false;
            }
        }

        public bool removeAllowance(string id)
        {
            try
            {
                string query = "delete from Allowance where AllowanceID = @id;";

                sqlParameters.Clear();
                sqlParameters.Add(dbHelper.toSQLParam("id", int.Parse(id)));
                
                return dbHelper.ExecuteNonQuery(query, sqlParameters.ToArray());
            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);
                return false;
            }
        }


        public DataTable getAllowance()
        {
            try
            {
                string query = "select * from Allowance";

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
