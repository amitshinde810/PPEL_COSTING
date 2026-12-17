using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

/// <summary>
/// Summary description for DBHelper
/// </summary>
public class DBHelper
{
    
	public DBHelper()
	{
		//
		// TODO: Add constructor logic here
		//
      
	}

    public static DataTable ExecuteQuery(string query )
    {
        DataTable dt = new DataTable();

        string connStr = ConfigurationManager.ConnectionStrings["CONNECT_TO_OLDERP"].ConnectionString;

        using (SqlConnection con = new SqlConnection(connStr))
        {
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        }

        return dt;
    }
}
