using System;
using System.Data;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

/// <summary>
/// Summary description for GateServiceInward_BL
/// </summary>
public class GateServiceInward_BL
{
	public GateServiceInward_BL()
	{
		//
		// TODO: Add constructor logic here
		//
	}
 #region Parameterise Constructor
    public GateServiceInward_BL(int Id)
    {
        SIM_CODE = Id;
    }
    #endregion

    #region "Data Members"
    DatabaseAccessLayer DL_DBAccess = null;
    DataSet ds = null;
    SqlParameter[] para = null;

    static DataTable dt2 = new DataTable();
    #endregion

    #region Variables

    private int _SIM_CODE;
    private int _SIM_CM_CODE;
    private int _SIM_INWARD_TYPE;
    private int _SIM_NO;
    private string _SIM_TYPE;
    private DateTime _SIM_DATE;
    private int _SIM_P_CODE;
    private string _SIM_CHALLAN_NO;
    private DateTime _SIM_CHAL_DATE;
    private string _SIM_EGP_NO;
    private string _SIM_LR_NO;
    private string _SIM_OCT_NO;
    private string _SIM_VEH_NO;
    private int _SIM_SITE_CODE;
    private int _SIM_UOM_CODE;

    private string _SIM_INV_NO;
    private DateTime _SIM_INV_DATE;
    private string _SIM_TRANSPORATOR_NAME;
    private string _SID_BATCH_NO;



    private double _SIM_SUBTOAL;

    private double _SIM_CGST;
    private double _SIM_SGST;
    private double _SIM_IGST;
    private double _SIM_FINALAMT;



    public string message = "";

    public string Msg = "";
    #endregion

    #region Public Properties
    public int SIM_CODE
    {
        get { return _SIM_CODE; }
        set { _SIM_CODE = value; }
    }
    public int SIM_CM_CODE
    {
        get { return _SIM_CM_CODE; }
        set { _SIM_CM_CODE = value; }
    }
    public int SIM_INWARD_TYPE
    {
        get { return _SIM_INWARD_TYPE; }
        set { _SIM_INWARD_TYPE = value; }
    }

    public int SIM_NO
    {
        get { return _SIM_NO; }
        set { _SIM_NO = value; }
    }

    public string SIM_TYPE
    {
        get { return _SIM_TYPE; }
        set { _SIM_TYPE = value; }
    }
    public DateTime SIM_DATE
    {
        get { return _SIM_DATE; }
        set { _SIM_DATE = value; }
    }
    public int SIM_P_CODE
    {
        get { return _SIM_P_CODE; }
        set { _SIM_P_CODE = value; }
    }
    public string SIM_CHALLAN_NO
    {
        get { return _SIM_CHALLAN_NO; }
        set { _SIM_CHALLAN_NO = value; }
    }
    public DateTime SIM_CHAL_DATE
    {
        get { return _SIM_CHAL_DATE; }
        set { _SIM_CHAL_DATE = value; }
    }
    public string SIM_EGP_NO
    {
        get { return _SIM_EGP_NO; }
        set { _SIM_EGP_NO = value; }
    }
    public string SIM_LR_NO
    {
        get { return _SIM_LR_NO; }
        set { _SIM_LR_NO = value; }
    }
    public string SIM_OCT_NO
    {
        get { return _SIM_OCT_NO; }
        set { _SIM_OCT_NO = value; }
    }
    public string SIM_VEH_NO
    {
        get { return _SIM_VEH_NO; }
        set { _SIM_VEH_NO = value; }
    }
    public int SIM_SITE_CODE
    {
        get { return _SIM_SITE_CODE; }
        set { _SIM_SITE_CODE = value; }
    }

    public int SIM_UOM_CODE
    {
        get { return _SIM_UOM_CODE; }
        set { _SIM_UOM_CODE = value; }
    }

    public string SIM_INV_NO
    {
        get { return _SIM_INV_NO; }
        set { _SIM_INV_NO = value; }
    }

    public DateTime SIM_INV_DATE
    {
        get { return _SIM_INV_DATE; }
        set { _SIM_INV_DATE = value; }
    }
    public string SIM_TRANSPORATOR_NAME
    {
        get { return _SIM_TRANSPORATOR_NAME; }
        set { _SIM_TRANSPORATOR_NAME = value; }
    }
    public string SID_BATCH_NO
    {
        get { return _SID_BATCH_NO; }
        set { _SID_BATCH_NO = value; }
    }

    public double SIM_SUBTOAL
    {
        get { return _SIM_SUBTOAL; }
        set { _SIM_SUBTOAL = value; }
    }

    public double SIM_CGST
    {
        get { return _SIM_CGST; }
        set { _SIM_CGST = value; }
    }

    public double SIM_SGST
    {
        get { return _SIM_SGST; }
        set { _SIM_SGST = value; }
    }
    public double SIM_IGST
    {
        get { return _SIM_IGST; }
        set { _SIM_IGST = value; }
    }

    public double SIM_FINALAMT
    {
        get { return _SIM_FINALAMT; }
        set { _SIM_FINALAMT = value; }
    }






    int PK_CODE;

    #endregion

    #region FillGrid
    public void FillGrid(GridView XGrid)
    {
        DataTable dt = new DataTable();
        DL_DBAccess = new DatabaseAccessLayer();
        try
        {
            dt = CommonClasses.Execute("select SIM_CODE,SIM_NO,SIM_DATE,SIM_CHALLAN_NO,convert(varchar,SIM_CHAL_DATE,106) as SIM_CHAL_DATE ,P_NAME from GATE_SERVICE_INWARD_MASTER,PARTY_MASTER where GATE_SERVICE_INWARD_MASTER.SIM_P_CODE=PARTY_MASTER.P_CODE AND GATE_SERVICE_INWARD_MASTER.ES_DELETE=0 and SIM_CM_CODE=" + SIM_CM_CODE + "");
            XGrid.DataSource = dt;
            XGrid.DataBind();
        }
        catch (Exception ex)
        {
        }
    }
    #endregion

    #region Save
    public bool Save(GridView XGrid)
    {
        bool result = false;
        try
        {
            DL_DBAccess = new DatabaseAccessLayer();
        }
        catch (Exception ex)
        { }
        try
        {
            //Inserting Inward Master Part
            SqlParameter[] par = new SqlParameter[17];
            par[0] = new SqlParameter("@PROCESS", "Insert");
            par[1] = new SqlParameter("@SIM_CODE", DBNull.Value);
            par[2] = new SqlParameter("@SIM_CM_CODE", SIM_CM_CODE);
            par[3] = new SqlParameter("@SIM_INWARD_TYPE", SIM_INWARD_TYPE);
            par[4] = new SqlParameter("@SIM_NO", SIM_NO);
            par[5] = new SqlParameter("@SIM_TYPE", SIM_TYPE);
            par[6] = new SqlParameter("@SIM_DATE", SIM_DATE);
            par[7] = new SqlParameter("@SIM_P_CODE", SIM_P_CODE);
            par[8] = new SqlParameter("@SIM_CHALLAN_NO", SIM_CHALLAN_NO);
            par[9] = new SqlParameter("@SIM_CHAL_DATE", SIM_CHAL_DATE);
            par[10] = new SqlParameter("@SIM_EGP_NO", SIM_EGP_NO);
            par[11] = new SqlParameter("@SIM_LR_NO", SIM_LR_NO);
            par[12] = new SqlParameter("@SIM_OCT_NO", SIM_OCT_NO);
            par[13] = new SqlParameter("@SIM_VEH_NO", SIM_VEH_NO);
            //par[14] = new SqlParameter("@SIM_SITE_CODE", SIM_SITE_CODE);
            par[14] = new SqlParameter("@SIM_INV_NO", SIM_INV_NO);
            par[15] = new SqlParameter("@SIM_INV_DATE", SIM_INV_DATE);
            par[16] = new SqlParameter("@SIM_TRANSPORATOR_NAME", SIM_TRANSPORATOR_NAME);

            //par[17] = new SqlParameter("@SIM_SUBTOAL", SIM_SUBTOAL);
            //par[18] = new SqlParameter("@SIM_CGST", SIM_CGST);
            //par[19] = new SqlParameter("@SIM_SGST", SIM_SGST);
            //par[20] = new SqlParameter("@SIM_IGST", SIM_IGST);
            //par[21] = new SqlParameter("@SIM_FINALAMT", SIM_FINALAMT);


            result = DL_DBAccess.Insertion_Updation_Delete("SP_INSERT_GATE_SERVICE_INWARD_MASTER", par, out message, out PK_CODE);
            if (result == true)
            {
                bool shortclose = false;
                for (int i = 0; i < XGrid.Rows.Count; i++)
                {

                    int SID_SIM_CODE = PK_CODE;
                    int SID_I_CODE = Convert.ToInt32(((Label)XGrid.Rows[i].FindControl("lblSID_I_CODE")).Text);
                    float SID_CH_QTY = float.Parse(((Label)XGrid.Rows[i].FindControl("lblSID_CH_QTY")).Text);
                    double SID_REV_QTY = float.Parse(((Label)XGrid.Rows[i].FindControl("lblSID_REV_QTY")).Text);
                    float SID_SQTY = float.Parse(((Label)XGrid.Rows[i].FindControl("lblSID_REV_QTY")).Text);
                    int SID_CPOM_CODE = Convert.ToInt32(((Label)XGrid.Rows[i].FindControl("lblSID_CPOM_CODE")).Text);
                    float SID_RATE = float.Parse(((Label)XGrid.Rows[i].FindControl("lblSID_RATE")).Text);
                    string SID_REMARK = ((Label)XGrid.Rows[i].FindControl("lblSID_REMARK")).Text;
                    int SID_UOM_CODE = 0;// Convert.ToInt32(((Label)XGrid.Rows[i].FindControl("lblUOM_CODE")).Text);
                    string SID_BATCH_NO = ((Label)XGrid.Rows[i].FindControl("lblSID_BATCH_NO")).Text;
                    string SID_PROCESS_CODE = ((Label)XGrid.Rows[i].FindControl("lblSID_PROCESS_CODE")).Text;

                    int ASS_I_CODE = SID_I_CODE;
                    string SID_TUR_QTY = "0";
                    string SID_TUR_WEIGHT = "0";

                    if (SIM_TYPE == "OUTCUSTINV")
                    {
                        SID_TUR_QTY = ((Label)XGrid.Rows[i].FindControl("lblSID_TUR_QTY")).Text;
                        SID_TUR_WEIGHT = ((Label)XGrid.Rows[i].FindControl("lblSID_TUR_WEIGHT")).Text;
                    }

                    //Inserting Inward Detail Part
                    SqlParameter[] par1 = new SqlParameter[15];
                    par1[0] = new SqlParameter("@PROCESS", "Insert");
                    par1[1] = new SqlParameter("@SID_SIM_CODE", SID_SIM_CODE);
                    par1[2] = new SqlParameter("@SID_I_CODE", SID_I_CODE);
                    par1[3] = new SqlParameter("@SID_CH_QTY", SID_CH_QTY);
                    par1[4] = new SqlParameter("@SID_REV_QTY", SID_REV_QTY);
                    par1[5] = new SqlParameter("@SID_SQTY", SID_SQTY);
                    par1[6] = new SqlParameter("@SID_CPOM_CODE", SID_CPOM_CODE);
                    par1[7] = new SqlParameter("@SID_RATE", SID_RATE);
                    par1[8] = new SqlParameter("@SID_REMARK", SID_REMARK);
                    par1[9] = new SqlParameter("@SID_UOM_CODE", SID_UOM_CODE);
                    par1[10] = new SqlParameter("@PK_CODE", DBNull.Value);
                    par1[11] = new SqlParameter("@SID_BATCH_NO", SID_BATCH_NO);
                    par1[12] = new SqlParameter("@SID_PROCESS_CODE", SID_PROCESS_CODE);

                    par1[13] = new SqlParameter("@SID_TUR_QTY", SID_TUR_QTY);
                    par1[14] = new SqlParameter("@SID_TUR_WEIGHT", SID_TUR_WEIGHT);

                    result = DL_DBAccess.Insertion_Updation_Delete("SP_INSERT_GATE_SERVICE_INWARD_DETAIL", par1, out message);

                    double SID_REV_QTYy = SID_REV_QTY;
                    if (SIM_P_CODE.ToString() == "-2147483271")
                    {
                        CommonClasses.Execute("Update SERVICE_INWARD_DETAIL set SID_INSP_FLG=1 where SID_SIM_CODE='" + SID_SIM_CODE + "'");
                    }
                    
                   
                }


            }
        }
        catch (Exception Ex)
        {
            CommonClasses.SendError("Material Inward", "Save", Ex.Message);

        }
        return result;
    }
    #endregion

    #region Update
    public bool Update(GridView XGrid)
    {
        bool result = false;
        DL_DBAccess = new DatabaseAccessLayer();
        try
        {
            DataTable dtInwardDetail = CommonClasses.Execute("select SID_SIM_CODE,SID_I_CODE,SID_RATE,SID_REV_QTY,SID_CPOM_CODE from GATE_SERVICE_INWARD_DETAIL,GATE_SERVICE_INWARD_MASTER where SID_SIM_CODE=SIM_CODE and SID_SIM_CODE='" + SIM_CODE + "' and GATE_SERVICE_INWARD_MASTER.ES_DELETE='0'");
            
            //updating Master Record
            SqlParameter[] par = new SqlParameter[17];
            par[0] = new SqlParameter("@PROCESS", "Update");
            par[1] = new SqlParameter("@SIM_CODE", SIM_CODE);
            par[2] = new SqlParameter("@SIM_CM_CODE", SIM_CM_CODE);
            par[3] = new SqlParameter("@SIM_INWARD_TYPE", SIM_INWARD_TYPE);
            par[4] = new SqlParameter("@SIM_NO", SIM_NO);
            par[5] = new SqlParameter("@SIM_TYPE", SIM_TYPE);
            par[6] = new SqlParameter("@SIM_DATE", SIM_DATE);
            par[7] = new SqlParameter("@SIM_P_CODE", SIM_P_CODE);
            par[8] = new SqlParameter("@SIM_CHALLAN_NO", SIM_CHALLAN_NO);
            par[9] = new SqlParameter("@SIM_CHAL_DATE", SIM_CHAL_DATE);
            par[10] = new SqlParameter("@SIM_EGP_NO", SIM_EGP_NO);
            par[11] = new SqlParameter("@SIM_LR_NO", SIM_LR_NO);
            par[12] = new SqlParameter("@SIM_OCT_NO", SIM_OCT_NO);
            par[13] = new SqlParameter("@SIM_VEH_NO", SIM_VEH_NO);
            //par[14] = new SqlParameter("@SIM_SITE_CODE", SIM_SITE_CODE);
            par[14] = new SqlParameter("@SIM_INV_NO", SIM_INV_NO);
            par[15] = new SqlParameter("@SIM_INV_DATE", SIM_INV_DATE);
            par[16] = new SqlParameter("@SIM_TRANSPORATOR_NAME", SIM_TRANSPORATOR_NAME);

            //par[17] = new SqlParameter("@SIM_SUBTOAL", SIM_SUBTOAL);
            //par[18] = new SqlParameter("@SIM_CGST", SIM_CGST);
            //par[19] = new SqlParameter("@SIM_SGST", SIM_SGST);
            //par[20] = new SqlParameter("@SIM_IGST", SIM_IGST);
            //par[21] = new SqlParameter("@SIM_FINALAMT", SIM_FINALAMT);


            result = DL_DBAccess.Insertion_Updation_Delete("SP_INSERT_GATE_SERVICE_INWARD_MASTER", par, out message, out PK_CODE);
            //result = DL_DBAccess.Insertion_Updation_Delete_Modify("SP_UPDATE_SERVICE_INWARD_MASTER", par, out PK_CODE);


            //Deleteing Inward Detail part
            if (result == true)
            {
                CommonClasses.Execute("DELETE FROM GATE_SERVICE_INWARD_DETAIL WHERE SID_SIM_CODE='" + PK_CODE + "'");
                //CommonClasses.Execute("DELETE FROM STOCK_LEDGER WHERE STL_DOC_NO='" + PK_CODE + "' and  STL_DOC_TYPE='" + SIM_TYPE + "'");
                //CommonClasses.Execute("DELETE FROM GIN_STOCK_LEDGER where GL_DOC_ID='" + PK_CODE + "' and GL_DOC_TYPE='" + SIM_TYPE + "'");

            }

            if (result == true)
            {

                for (int i = 0; i < XGrid.Rows.Count; i++)
                {

                    int SID_SIM_CODE = PK_CODE;
                    int SID_I_CODE = Convert.ToInt32(((Label)XGrid.Rows[i].FindControl("lblSID_I_CODE")).Text);
                    float SID_CH_QTY = float.Parse(((Label)XGrid.Rows[i].FindControl("lblSID_CH_QTY")).Text);
                    double SID_REV_QTY = float.Parse(((Label)XGrid.Rows[i].FindControl("lblSID_REV_QTY")).Text);
                    float SID_SQTY = float.Parse(((Label)XGrid.Rows[i].FindControl("lblSID_REV_QTY")).Text);
                    int SID_CPOM_CODE = Convert.ToInt32(((Label)XGrid.Rows[i].FindControl("lblSID_CPOM_CODE")).Text);
                    float SID_RATE = float.Parse(((Label)XGrid.Rows[i].FindControl("lblSID_RATE")).Text);
                    string SID_REMARK = ((Label)XGrid.Rows[i].FindControl("lblSID_REMARK")).Text;
                    int SID_UOM_CODE = 0;// Convert.ToInt32(((Label)XGrid.Rows[i].FindControl("lblUOM_CODE")).Text);

                    string SID_BATCH_NO = ((Label)XGrid.Rows[i].FindControl("lblSID_BATCH_NO")).Text;

                    string SID_PROCESS_CODE = ((Label)XGrid.Rows[i].FindControl("lblSID_PROCESS_CODE")).Text;

                    string SID_TUR_QTY = "0";
                    string SID_TUR_WEIGHT = "0";
                    int ASS_I_CODE = SID_I_CODE;

                    if (SIM_TYPE == "OUTCUSTINV")
                    {
                        SID_TUR_QTY = ((Label)XGrid.Rows[i].FindControl("lblSID_TUR_QTY")).Text;
                        SID_TUR_WEIGHT = ((Label)XGrid.Rows[i].FindControl("lblSID_TUR_WEIGHT")).Text;
                    }
                    
                    //Inserting new Inward Detail Part

                    SqlParameter[] par1 = new SqlParameter[15];
                    par1[0] = new SqlParameter("@PROCESS", "Insert");
                    par1[1] = new SqlParameter("@SID_SIM_CODE", SID_SIM_CODE);
                    par1[2] = new SqlParameter("@SID_I_CODE", SID_I_CODE);
                    par1[3] = new SqlParameter("@SID_CH_QTY", SID_CH_QTY);
                    par1[4] = new SqlParameter("@SID_REV_QTY", SID_REV_QTY);
                    par1[5] = new SqlParameter("@SID_SQTY", SID_SQTY);
                    par1[6] = new SqlParameter("@SID_CPOM_CODE", SID_CPOM_CODE);
                    par1[7] = new SqlParameter("@SID_RATE", SID_RATE);
                    par1[8] = new SqlParameter("@SID_REMARK", SID_REMARK);
                    par1[9] = new SqlParameter("@SID_UOM_CODE", SID_UOM_CODE);
                    par1[10] = new SqlParameter("@PK_CODE", DBNull.Value);
                    par1[11] = new SqlParameter("@SID_BATCH_NO", SID_BATCH_NO);
                    par1[12] = new SqlParameter("@SID_PROCESS_CODE", SID_PROCESS_CODE);

                    par1[13] = new SqlParameter("@SID_TUR_QTY", SID_TUR_QTY);
                    par1[14] = new SqlParameter("@SID_TUR_WEIGHT", SID_TUR_WEIGHT);

                    result = DL_DBAccess.Insertion_Updation_Delete("SP_INSERT_GATE_SERVICE_INWARD_DETAIL", par1, out message);

                     
                }

            }
        }
        catch (Exception Ex)
        {
            CommonClasses.SendError("Material Inward", "Update", Ex.Message);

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
            //Update Master Table Flag
            DL_DBAccess = new DatabaseAccessLayer();
            SqlParameter[] par = new SqlParameter[4];
            par[0] = new SqlParameter("@PK_CODE", SIM_CODE);
            par[1] = new SqlParameter("@PK_Field", "SIM_CODE");
            par[2] = new SqlParameter("@ES_DELETE", "1");
            par[3] = new SqlParameter("@DELETE", "ES_DELETE");
            par[4] = new SqlParameter("@TABLE_NAME", "SERVICE_INWARD_MASTER");
            result = DL_DBAccess.Insertion_Updation_Delete("SP_CM_DELETE", par);

            if (result == true)
            {
                

            }

            return result;
        }
        catch (Exception Ex)
        {
            CommonClasses.SendError("Material Inward", "Delete", Ex.Message);

            return false;
        }
        finally
        { }
    }
    #endregion

    #region CheckExistSaveNo
    public bool CheckExistSaveNo(string genpono, string IN_MSIM_CM_CODE)
    {
        bool res = false;
        try
        {
            DataTable dt = CommonClasses.Execute("Select SIM_NO from GATE_SERVICE_INWARD_MASTER where ES_DELETE<> '1' and SIM_NO='" + genpono + "' and SIM_CM_CODE=" + IN_MSIM_CM_CODE + "");
            if (dt.Rows.Count > 0)
            {
                res = true;
                //MessageBox.Show("GIN  Number Already Exists");
                // throw new Exception("Inward Number Already Exists");
            }
        }
        catch (Exception Ex)
        {
            CommonClasses.SendError("Material Inward", "CheckExistSaveNo", Ex.Message);

        }
        return res;
    }
    #endregion

}
