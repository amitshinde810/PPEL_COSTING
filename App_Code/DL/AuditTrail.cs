
using System;
using System.Data;
using System.Data.SqlClient;

public class AuditTrail
{
    public static void SaveDifferences(
        SqlConnection con,
        SqlTransaction trans,
        DataTable oldTable,
        DataTable newTable,
        string userID,
        string userName,
        string module,
        string pageName,
        string tableName,
        string recordID)
    {
        if (oldTable == null || newTable == null)
            throw new Exception("Old/New DataTable cannot be null.");

        if (oldTable.Rows.Count == 0 || newTable.Rows.Count == 0)
            throw new Exception("Old/New record not found.");

        DataRow oldRow = oldTable.Rows[0];
        DataRow newRow = newTable.Rows[0];

        foreach (DataColumn col in oldTable.Columns)
        {
            string columnName = col.ColumnName;

            if (!newTable.Columns.Contains(columnName))
                continue;

            object oldValue = oldRow[columnName];
            object newValue = newRow[columnName];

            // Compare values including NULL
            bool isChanged = false;

            if (oldValue == DBNull.Value && newValue == DBNull.Value)
                isChanged = false;
            else if (oldValue == DBNull.Value || newValue == DBNull.Value)
                isChanged = true;
            else
                isChanged = !Object.Equals(oldValue, newValue);

            if (isChanged)
            {
                string oldText = oldValue == DBNull.Value ? null : Convert.ToString(oldValue);

                string newText = newValue == DBNull.Value ? null : Convert.ToString(newValue);

                string sql = @"
                INSERT INTO ERP_AUDIT_LOG
                (
                    USER_ID, USER_NAME, MODULE_NAME, PAGE_NAME, TABLE_NAME, RECORD_ID,  ACTION_TYPE, COLUMN_NAME, OLD_VALUE, NEW_VALUE, IP_ADDRESS, ACTION_DATE
                )
                VALUES
                (
                    @USER_ID, @USER_NAME, @MODULE, @PAGE, @TABLE, @RECORD,  'UPDATE', @COLUMN, @OLD, @NEW, @IP, GETDATE()
                )";

                using (SqlCommand cmd = new SqlCommand(sql, con, trans))
                {
                    cmd.Parameters.Add("@USER_ID", SqlDbType.VarChar, 50).Value = userID;
                    cmd.Parameters.Add("@USER_NAME", SqlDbType.VarChar, 100).Value = userName;
                    cmd.Parameters.Add("@MODULE", SqlDbType.VarChar, 100).Value = module;
                    cmd.Parameters.Add("@PAGE", SqlDbType.VarChar, 200).Value = pageName;
                    cmd.Parameters.Add("@TABLE", SqlDbType.VarChar, 100).Value = tableName;
                    cmd.Parameters.Add("@RECORD", SqlDbType.VarChar, 100).Value = recordID;
                    cmd.Parameters.Add("@COLUMN", SqlDbType.VarChar, 100).Value = columnName;

                    cmd.Parameters.Add("@OLD", SqlDbType.NVarChar, -1).Value = oldText == null ? (object)DBNull.Value : oldText;

                    cmd.Parameters.Add("@NEW", SqlDbType.NVarChar, -1).Value =  newText == null ? (object)DBNull.Value : newText;

                    string ip = System.Web.HttpContext.Current.Request.UserHostAddress;

                    cmd.Parameters.Add("@IP", SqlDbType.VarChar, 50).Value =  ip == null ? "" : ip;

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
