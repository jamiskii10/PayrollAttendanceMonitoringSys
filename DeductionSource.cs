using PayRollAttendanceSystem.Model;
using PayRollAttendanceSystem.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayRollAttendanceSystem.Data.Deduction
{
    public class DeductionSource
    {

        private DBHelper dbHelper;
        private List<SqlParameter> sqlParameters;

        public DeductionSource()
        {
            this.dbHelper = new DBHelper(RandomUtils.getConnectionString());
            this.sqlParameters = new List<SqlParameter>();
        }


        public bool addDeduction(DeductionModel model)
        {
            try
            {
                string query = "EXEC InsertDeduction @type, @amount;";

                sqlParameters.Clear();
                sqlParameters.Add(dbHelper.toSQLParam("type", model.DductType));
                sqlParameters.Add(dbHelper.toSQLParam("amount", model.Amount));


                return dbHelper.ExecuteNonQuery(query, sqlParameters.ToArray());
            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);
                return false;
            }
        }

        public bool updateDeduction(DeductionModel model)
        {
            try
            {
                string query = "update Deductory set DductType = @type, Amount = @amount where DductionID = @dductId;";

                sqlParameters.Clear();
                sqlParameters.Add(dbHelper.toSQLParam("dductId", int.Parse(model.DductionID)));
                sqlParameters.Add(dbHelper.toSQLParam("type", model.DductType));
                sqlParameters.Add(dbHelper.toSQLParam("amount", model.Amount));


                return dbHelper.ExecuteNonQuery(query, sqlParameters.ToArray());
            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);
                return false;
            }
        }

        public bool removeDeduction(string id)
        {
            try
            {
                string query = "delete from Deductory where DductionID = @dductId;";

                sqlParameters.Clear();
                sqlParameters.Add(dbHelper.toSQLParam("dductId", int.Parse(id)));

                return dbHelper.ExecuteNonQuery(query, sqlParameters.ToArray());
            }
            catch (Exception ex)
            {
                MessageBoxUtils.ErrorMessageBox("ERROR", ex.Message);
                return false;
            }
        }



        public DataTable getDeductions()
        {
            try
            {
                string query = "select * from Deductory";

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
