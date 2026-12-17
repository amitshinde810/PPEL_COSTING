using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

/// <summary>
/// Summary description for KPIMaster_BL
/// </summary>
public class KPIMaster_BL
{
    #region Data Members
    DatabaseAccessLayer DL_DBAccess = null;
    DataSet ds = null;
    SqlParameter[] para = null;
    public string Msg = "";
    #endregion

    #region Private Variables
    private int _KM_CODE;

    public int KM_CODE
    {
        get { return _KM_CODE; }
        set { _KM_CODE = value; }
    }

    private int _KM_CM_COMP_ID;

    public int KM_CM_COMP_ID
    {
        get { return _KM_CM_COMP_ID; }
        set { _KM_CM_COMP_ID = value; }
    }

    private string _KM_PARAMETER;

    public string KM_PARAMETER
    {
        get { return _KM_PARAMETER; }
        set { _KM_PARAMETER = value; }
    }
    private string _KM_UNIT;

    public string KM_UNIT
    {
        get { return _KM_UNIT; }
        set { _KM_UNIT = value; }
    }
    private string _KM_TREND;

    public string KM_TREND
    {
        get { return _KM_TREND; }
        set { _KM_TREND = value; }
    }
    private string _KM_TARGET;

    public string KM_TARGET
    {
        get { return _KM_TARGET; }
        set { _KM_TARGET = value; }
    }
    private string _KM_FREQUENCY;

    public string KM_FREQUENCY
    {
        get { return _KM_FREQUENCY; }
        set { _KM_FREQUENCY = value; }
    }
    private int _KM_DM_CODE;

    public int KM_DM_CODE
    {
        get { return _KM_DM_CODE; }
        set { _KM_DM_CODE = value; }
    }
    #endregion

    #region Constructor
    public KPIMaster_BL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public KPIMaster_BL(int Id)
    {
        _KM_CODE = Id;
    }
    #endregion

    #region GetRecords
    public DataTable GetRecords(string Type)
    {
        DataTable dt = new DataTable();
        DL_DBAccess = new DatabaseAccessLayer();
        try
        {
            SqlParameter[] Params = 
			{ 
				new SqlParameter("@KM_CODE",SqlDbType.Int),
				new SqlParameter("@KM_CM_COMP_ID",SqlDbType.Int),
				new SqlParameter("@KM_PARAMETER",SqlDbType.VarChar),
				new SqlParameter("@KM_UNIT",SqlDbType.Int),
               	new SqlParameter("@KM_TREND",SqlDbType.Int),
		        new SqlParameter("@KM_TARGET",SqlDbType.Bit),
				new SqlParameter("@KM_FREQUENCY",SqlDbType.Bit), 
                new SqlParameter("@KM_DM_CODE",SqlDbType.VarChar),
                new SqlParameter("@TYPE",SqlDbType.VarChar)
			};




            if (KM_CODE == 0)
            {
                Params[0].Value = DBNull.Value;
            }
            else
            {
                Params[0].Value = KM_CODE;
            }

            if (KM_CM_COMP_ID == 0)
            {
                Params[1].Value = DBNull.Value;
            }
            else
            {
                Params[1].Value = KM_CM_COMP_ID;
            }

            if (KM_PARAMETER != null)
            {
                Params[2].Value = KM_PARAMETER;
            }
            else
            {
                Params[2].Value = DBNull.Value;
            }
            if (KM_UNIT != null)
            {
                Params[3].Value = KM_UNIT;
            }
            else
            {
                Params[3].Value = DBNull.Value;
            }
            if (KM_TREND != null)
            {
                Params[4].Value = KM_TREND;
            }
            else
            {
                Params[4].Value = DBNull.Value;
            }


            if (KM_TARGET != null)
            {
                Params[5].Value = KM_TARGET;
            }
            else
            {
                Params[5].Value = DBNull.Value;
            }

            if (KM_FREQUENCY != null)
            {
                Params[6].Value = KM_FREQUENCY;
            }
            else
            {
                Params[6].Value = DBNull.Value;
            }
            if (KM_DM_CODE != null)
            {
                Params[7].Value = KM_DM_CODE;
            }
            else
            {
                Params[7].Value = DBNull.Value;
            }
            if (Type != null)
            {
                Params[8].Value = Type;
            }
            else
            {
                Params[8].Value = DBNull.Value;
            }
            dt = DL_DBAccess.SelectData("SP_KPI_MASTER_SELECT", Params);

            return dt;
        }
        catch (Exception ex)
        {
            //throw new Exception(ex.Message);
            CommonClasses.SendError("KPI Master Class", "GetInfo", ex.Message);
            return dt;
        }
    }
    #endregion

    #region GetInfo
    public void GetInfo()
    {
        DataTable dt = new DataTable();
        dt = GetRecords("GETINFO");

        if (dt.Rows.Count > 0)
        {
            KM_CODE = Convert.ToInt32(dt.Rows[0]["KM_CODE"]);
            KM_PARAMETER = dt.Rows[0]["KM_PARAMETER"].ToString();
            KM_UNIT = dt.Rows[0]["KM_UNIT"].ToString();
            KM_TREND = dt.Rows[0]["KM_TREND"].ToString();
            KM_TARGET = dt.Rows[0]["KM_TARGET"].ToString();
            KM_FREQUENCY = dt.Rows[0]["KM_FREQUENCY"].ToString();
            KM_DM_CODE = Convert.ToInt32(dt.Rows[0]["KM_DM_CODE"]);
        }
    }
    #endregion

    #region FillGrid
    public void FillGrid(GridView XGrid)
    {
        DataTable dt = new DataTable();
        dt = GetRecords("FILLGRID");

        XGrid.DataSource = dt;
        XGrid.DataBind();
    }
    #endregion

    #region CheckExistSaveName
    public bool CheckExistSaveName()
    {

        bool res = false;
        DataTable dt = new DataTable();
        // dt = GetRecords("CHECKSAVE");
        dt = GetRecords("CHECKUPDATE");

        if (dt.Rows.Count > 0)
            res = false;
        else
            res = true;

        return res;
    }
    #endregion

    #region ChkExstUpdateName
    public bool ChkExstUpdateName()
    {
        bool res = false;
        DataTable dt = new DataTable();
        dt = GetRecords("CHECKUPDATE");
        if (dt.Rows.Count > 0)
            res = false;
        else
            res = true;

        return res;
    }
    #endregion

    #region Save
    public bool Save()
    {
        bool result = false;
        DL_DBAccess = new DatabaseAccessLayer();
        try
        {
            if (CheckExistSaveName())
            {
                SqlParameter[] Params = 
			    { 
				    new SqlParameter("@KM_CM_COMP_ID",KM_CM_COMP_ID),
				    new SqlParameter("@KM_PARAMETER",KM_PARAMETER),
                    new SqlParameter("@KM_UNIT",KM_UNIT),
			        new SqlParameter("@KM_TREND",KM_TREND),  
                    new SqlParameter("@KM_TARGET",KM_TARGET),
                    new SqlParameter("@KM_FREQUENCY",KM_FREQUENCY),
			        new SqlParameter("@KM_DM_CODE",KM_DM_CODE) 
                };
                result = DL_DBAccess.Insertion_Updation_Delete("SP_KPI_MASTER_INSERT", Params);
            }
            else
            {
                Msg = "KPI Name Already Exist";
            }
        }
        catch (Exception Ex)
        {
            CommonClasses.SendError("KPI Master Class", "Save", Ex.Message);
        }
        return result;
    }
    #endregion

    #region Update
    public bool Update()
    {
        bool result = false;
        try
        {
            if (ChkExstUpdateName())
            {
                SqlParameter[] Params = 
			    { 
				    new SqlParameter("@KM_CODE",KM_CODE),
				    new SqlParameter("@KM_CM_COMP_ID",KM_CM_COMP_ID),
				    new SqlParameter("@KM_PARAMETER",KM_PARAMETER),
                    new SqlParameter("@KM_UNIT",KM_UNIT),
                    new SqlParameter("@KM_TREND",KM_TREND),
                    new SqlParameter("@KM_TARGET",KM_TARGET),
                    new SqlParameter("@KM_FREQUENCY",KM_FREQUENCY),
                    new SqlParameter("@KM_DM_CODE",KM_DM_CODE)
			    };
                result = DL_DBAccess.Insertion_Updation_Delete("SP_KPI_MASTER_UPDATE", Params);
            }
            else
            {
                Msg = "KPI Name Already Exist";
            }
        }
        catch (Exception Ex)
        {
            CommonClasses.SendError("KPI Master Class", "Update", Ex.Message);
        }
        return result;
    }
    #endregion

    #region Delete
    public bool Delete()
    {
        bool result = false;
        try
        {
            DL_DBAccess = new DatabaseAccessLayer();
            SqlParameter[] Params = { new SqlParameter("@KM_CODE", KM_CODE) };
            result = DL_DBAccess.Insertion_Updation_Delete("SP_KPI_MASTER_DELETE", Params);
            return result;
        }
        catch (Exception ex)
        {
            CommonClasses.SendError("KPI Master Class", "Delete", ex.Message);
            return false;
        }
        finally
        { }
    }
    #endregion
}
