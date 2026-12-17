using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

/// <summary>
/// Summary description for PremiumFreightCharges
/// </summary>
public class PremiumFreightCharges
{
    #region "Data Members"
    DatabaseAccessLayer DL_DBAccess = null;
    DataSet ds = null;
    SqlParameter[] para = null;
    public string Msg = "";
    #endregion

    public PremiumFreightCharges()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    #region Parameterise Constructor
    public PremiumFreightCharges(int Id)
    {
        PFCM_CODE = Id;
    }
    #endregion

    #region Private Variables
    private int _PFCM_CODE;

    public int PFCM_CODE
    {
        get { return _PFCM_CODE; }
        set { _PFCM_CODE = value; }
    }
    private int _PFCM_CM_CODE;

    public int PFCM_CM_CODE
    {
        get { return _PFCM_CM_CODE; }
        set { _PFCM_CM_CODE = value; }
    }
    private int _PFCM_CM_COMP_ID;

    public int PFCM_CM_COMP_ID
    {
        get { return _PFCM_CM_COMP_ID; }
        set { _PFCM_CM_COMP_ID = value; }
    }
    private int _PFCM_NO;

    public int PFCM_NO
    {
        get { return _PFCM_NO; }
        set { _PFCM_NO = value; }
    }
    private DateTime _PFCM_DATE;

    public DateTime PFCM_DATE
    {
        get { return _PFCM_DATE; }
        set { _PFCM_DATE = value; }
    }
    private int _PFCM_P_CODE;

    public int PFCM_P_CODE
    {
        get { return _PFCM_P_CODE; }
        set { _PFCM_P_CODE = value; }
    }
    private int _PFCM_I_CODE;

    public int PFCM_I_CODE
    {
        get { return _PFCM_I_CODE; }
        set { _PFCM_I_CODE = value; }
    }
    private string _PFCM_TO_LOCATION;

    public string PFCM_TO_LOCATION
    {
        get { return _PFCM_TO_LOCATION; }
        set { _PFCM_TO_LOCATION = value; }
    }
    private string _PFCM_FROM_LOCATION;

    public string PFCM_FROM_LOCATION
    {
        get { return _PFCM_FROM_LOCATION; }
        set { _PFCM_FROM_LOCATION = value; }
    }
    private string _PFCM_REASON;

    public string PFCM_REASON
    {
        get { return _PFCM_REASON; }
        set { _PFCM_REASON = value; }
    }
    private double _PFCM_COST;

    public double PFCM_COST
    {
        get { return _PFCM_COST; }
        set { _PFCM_COST = value; }
    }
    private double _PFCM_AMT;

    public double PFCM_AMT
    {
        get { return _PFCM_AMT; }
        set { _PFCM_AMT = value; }
    }
    private string _PFCM_TRANSPORT_MODE;

    public string PFCM_TRANSPORT_MODE
    {
        get { return _PFCM_TRANSPORT_MODE; }
        set { _PFCM_TRANSPORT_MODE = value; }
    }
    private string _PFCM_VEHICLE_NO;

    public string PFCM_VEHICLE_NO
    {
        get { return _PFCM_VEHICLE_NO; }
        set { _PFCM_VEHICLE_NO = value; }
    }
    private string _PFCM_DRIVER_NAME;

    public string PFCM_DRIVER_NAME
    {
        get { return _PFCM_DRIVER_NAME; }
        set { _PFCM_DRIVER_NAME = value; }
    }
    private bool _PFCM_IS_APPROVE;

    public bool PFCM_IS_APPROVE
    {
        get { return _PFCM_IS_APPROVE; }
        set { _PFCM_IS_APPROVE = value; }
    }
    #endregion

    #region Public Methods

    #region GetInfo
    public void GetInfo()
    {
        DataTable dt = new DataTable();
        dt = CommonClasses.Execute("SELECT * FROM PREMIUM_FREIGHT_CHARGES_MASTER WHERE ES_DELETE=0 AND PFCM_CM_COMP_ID='" + PFCM_CM_COMP_ID + "' AND PFCM_CM_CODE='" + PFCM_CM_CODE + "' and PFCM_CODE='" + PFCM_CODE + "'");

        if (dt.Rows.Count > 0)
        {
            PFCM_CODE = Convert.ToInt32(dt.Rows[0]["PFCM_CODE"]);
            PFCM_CM_CODE = Convert.ToInt32(dt.Rows[0]["PFCM_CM_CODE"]);
            PFCM_CM_COMP_ID = Convert.ToInt32(dt.Rows[0]["PFCM_CM_COMP_ID"]);
            PFCM_NO = Convert.ToInt32(dt.Rows[0]["PFCM_NO"]);
            PFCM_I_CODE = Convert.ToInt32(dt.Rows[0]["PFCM_I_CODE"]);
            PFCM_DATE = Convert.ToDateTime(dt.Rows[0]["PFCM_DATE"]);
            PFCM_P_CODE = Convert.ToInt32(dt.Rows[0]["PFCM_P_CODE"].ToString());
            PFCM_I_CODE = Convert.ToInt32(dt.Rows[0]["PFCM_I_CODE"]);
            PFCM_TO_LOCATION = dt.Rows[0]["PFCM_TO_LOCATION"].ToString();
            PFCM_FROM_LOCATION = dt.Rows[0]["PFCM_FROM_LOCATION"].ToString();
            PFCM_REASON = dt.Rows[0]["PFCM_REASON"].ToString();
            PFCM_COST = Convert.ToDouble(dt.Rows[0]["PFCM_COST"]);
            PFCM_AMT = Convert.ToDouble(dt.Rows[0]["PFCM_AMT"]);
            PFCM_TRANSPORT_MODE = dt.Rows[0]["PFCM_TRANSPORT_MODE"].ToString();
            PFCM_VEHICLE_NO = dt.Rows[0]["PFCM_VEHICLE_NO"].ToString();
            PFCM_DRIVER_NAME = dt.Rows[0]["PFCM_DRIVER_NAME"].ToString();
            //PFCM_IS_APPROVE = Convert.ToBoolean(dt.Rows[0]["PFCM_IS_APPROVE"]);

            if (dt.Rows[0]["PFCM_DATE"].ToString() != "")
            {
                PFCM_DATE = Convert.ToDateTime(dt.Rows[0]["PFCM_DATE"].ToString());
            }
            else
            {
                PFCM_DATE = Convert.ToDateTime(System.DateTime.Now.ToString("dd/MMM/yyyy"));
            }
        }
    }
    #endregion

    #region FillGrid
    public void FillGrid(GridView XGrid)
    {

        DataTable dt = new DataTable();
        dt = CommonClasses.Execute("SELECT PFCM_CODE,I_CODENO,I_NAME,PFCM_TO_LOCATION,PFCM_FROM_LOCATION,PFCM_IS_APPROVE FROM PREMIUM_FREIGHT_CHARGES_MASTER,ITEM_MASTER WHERE PREMIUM_FREIGHT_CHARGES_MASTER.ES_DELETE=0 AND ITEM_MASTER.ES_DELETE=0 AND PFCM_CM_CODE='" + PFCM_CM_CODE + "' AND PFCM_CM_COMP_ID='" + PFCM_CM_COMP_ID + "' AND ITEM_MASTER.I_CODE=PREMIUM_FREIGHT_CHARGES_MASTER.PFCM_I_CODE");
        XGrid.DataSource = dt;
        XGrid.DataBind();
    }
    #endregion

    #region CheckExistSaveName
    public bool CheckExistSaveName()
    {
        bool res = false;
        DataTable dt = new DataTable();
        //dt = GetRecords();
        //dt = CommonClasses.Execute("Select I_CODE,I_CODENO,I_NAME FROM PREMIUM_FREIGHT_CHARGES_MASTER WHERE (I_CODENO=lower('" + I_CODENO + "')) and ES_DELETE=0");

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
        //dt = GetRecords();
        //dt = CommonClasses.Execute("SELECT * FROM ITEM_MASTER WHERE ES_DELETE='0' AND I_CODE != '" + I_CODE + "' AND lower(I_CODENO) = lower('" + I_CODENO + "')");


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
                string Code = CommonClasses.GetMaxId("Select Max(PFCM_CODE) from PREMIUM_FREIGHT_CHARGES_MASTER");
                result = CommonClasses.Execute1("INSERT INTO PREMIUM_FREIGHT_CHARGES_MASTER (PFCM_CM_CODE,PFCM_CM_COMP_ID,PFCM_NO,PFCM_DATE,PFCM_P_CODE,PFCM_I_CODE,PFCM_TO_LOCATION,PFCM_FROM_LOCATION,PFCM_REASON,PFCM_COST,PFCM_AMT,PFCM_TRANSPORT_MODE,PFCM_VEHICLE_NO,PFCM_DRIVER_NAME) VALUES('" + PFCM_CM_CODE + "','" + PFCM_CM_COMP_ID + "','" + PFCM_NO + "','" + PFCM_DATE.ToString("dd/MMM/yyyy") + "','" + PFCM_P_CODE + "','" + PFCM_I_CODE + "','" + PFCM_TO_LOCATION + "','" + PFCM_FROM_LOCATION + "','" + PFCM_REASON + "','" + PFCM_COST + "','" + PFCM_AMT + "','" + PFCM_TRANSPORT_MODE + "','" + PFCM_VEHICLE_NO + "','" + PFCM_DRIVER_NAME + "')");
            }
            else
            {
                Msg = "Item Code Already Exist";
            }
        }
        catch (Exception Ex)
        {
            CommonClasses.SendError("Premium Freight Charges", "Save", Ex.Message);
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
                result = CommonClasses.Execute1("UPDATE PREMIUM_FREIGHT_CHARGES_MASTER SET PFCM_CM_CODE='" + PFCM_CM_CODE + "',PFCM_CM_COMP_ID='" + PFCM_CM_COMP_ID + "',PFCM_NO='" + PFCM_NO + "',PFCM_DATE='" + PFCM_DATE.ToString("dd/MMM/yyyy") + "',PFCM_P_CODE='" + PFCM_P_CODE + "',PFCM_I_CODE='" + PFCM_I_CODE + "',PFCM_TO_LOCATION='" + PFCM_TO_LOCATION + "',PFCM_FROM_LOCATION='" + PFCM_FROM_LOCATION + "',PFCM_REASON='" + PFCM_REASON + "',PFCM_COST='" + PFCM_COST + "',PFCM_AMT='" + PFCM_AMT + "',PFCM_TRANSPORT_MODE='" + PFCM_TRANSPORT_MODE + "',PFCM_VEHICLE_NO='" + PFCM_VEHICLE_NO + "',PFCM_DRIVER_NAME='" + PFCM_DRIVER_NAME + "' where PFCM_CODE='" + PFCM_CODE + "'");
            }
            else
            {
                Msg = "Item Code Already Exist";
            }
        }
        catch (Exception Ex)
        {
            CommonClasses.SendError("inished Product Class", "Update", Ex.Message);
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
            result = CommonClasses.Execute1("UPDATE PREMIUM_FREIGHT_CHARGES_MASTER SET ES_DELETE = 1 WHERE PFCM_CODE='" + PFCM_CODE + "'");
            return result;
        }
        catch (Exception ex)
        {
            CommonClasses.SendError("Premium Freight Charges", "Delete", ex.Message);
            return false;
        }
        finally
        { }
    }
    #endregion

    #endregion
}
