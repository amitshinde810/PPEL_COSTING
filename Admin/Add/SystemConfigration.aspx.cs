using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

public partial class Admin_Add_SystemConfigration : System.Web.UI.Page
{
    # region Variables
    static int mlCode = 0;
    static string right = "";
    # endregion

    #region Page_Load
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrEmpty((string)Session["CompanyId"]) && string.IsNullOrEmpty((string)Session["Username"]))
            {
                Response.Redirect("~/Default.aspx", false);
            }
            else
            {
                if (!IsPostBack)
                {
                    try
                    {
                        
                        ViewRec("MOD");
                    }
                    catch (Exception ex)
                    {
                        CommonClasses.SendError("System Configration", "Page_Load", ex.Message);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            CommonClasses.SendError("System Configration", "Page_Load", ex.Message);
        }
    }
    #endregion

    #region ShowMessage
    public bool ShowMessage(string DiveName, string Message, string MessageType)
    {
        try
        {
            if ((!ClientScript.IsStartupScriptRegistered("regMostrarMensagem")))
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "regMostrarMensagem", "MostrarMensagem('" + DiveName + "', '" + Message + "', '" + MessageType + "');", true);
            }
            return true;
        }
        catch (Exception Ex)
        {
            CommonClasses.SendError("Syetem Configration", "ShowMessage", Ex.Message);
            return false;
        }
    }
    #endregion

    #region Cancel Button
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        try
        {
            CancelRecord();
            if (CheckValid())
            {
                popUpPanel5.Visible = true;
                ModalPopupPrintSelection.Show();
            }
            else
            {
                CancelRecord();
            }
        }
        catch (Exception ex)
        {
            CommonClasses.SendError("System Configration", "btnCancel_Click", ex.Message.ToString());
        }
    }
    #endregion

    #region CancelRecord
    private void CancelRecord()
    {
        try
        {
            if (mlCode != 0 && mlCode != null)
            {
                CommonClasses.RemoveModifyLock("SYSTEM_CONFIG_SETTING", "MODIFY", "SCS_CODE", mlCode);
            }
            Response.Redirect("~/Admin/Default.aspx", false);
        }
        catch (Exception ex)
        {
            CommonClasses.SendError("System Configration", "btnCancel_Click", ex.Message);
        }
    }
    #endregion

    #region CheckValid
    private bool CheckValid()
    {
        bool flag = false;
        try
        {
             
        }
        catch (Exception Ex)
        {
            CommonClasses.SendError("System Configration", "CheckValid", Ex.Message);
        }
        return flag;
    }
    #endregion

    #region btnOk_Click
    protected void btnOk_Click(object sender, EventArgs e)
    {
        CancelRecord();
    }
    #endregion

    #region btnCancel1_Click
    protected void btnCancel1_Click(object sender, EventArgs e)
    {
    }
    #endregion

    #region ViewRec
    private void ViewRec(string str)
    {
        try
        {
            DataTable dt = new DataTable();

            dt = CommonClasses.Execute("SELECT * FROM SYSTEM_CONFIG_SETTING WHERE SCS_COMP_ID= " + (string)Session["CompanyId"] + "");

            if (dt.Rows.Count > 0)
            {
                //ddlTallyDisc.SelectedValue = dt.Rows[0]["SCS_DISC_TALLY_CODE"].ToString();
                //ddlTallyPackAmt.SelectedValue = dt.Rows[0]["SCS_PACKAMT_TALLY_CODE"].ToString();
                //ddlTallyOther.SelectedValue = dt.Rows[0]["SCS_OTHER_TALLY_CODE"].ToString();
                //ddlTallyFreight.SelectedValue = dt.Rows[0]["SCS_FREIGHT_TALLY_CODE"].ToString();
                //ddlTallyInsurance.SelectedValue = dt.Rows[0]["SCS_INSUR_TALLY_CODE"].ToString();
                //ddlTallyTrans.SelectedValue = dt.Rows[0]["SCS_TRANBS_TAYYLY_CODE"].ToString();
                //ddlTallyOctri.SelectedValue = dt.Rows[0]["SCS_OCTRI_TALLY_CODE"].ToString();
                //ddlTallyTcs.SelectedValue = dt.Rows[0]["SCS_TCS_TALLY_CODE"].ToString();
                //ddlTallyAdvDuty.SelectedValue = dt.Rows[0]["SCS_ADV_TALLY_CODE"].ToString();



                 chkIntransit.Checked =Convert.ToBoolean(dt.Rows[0]["SCS_INTRANSIT"].ToString());
                  chkVendor.Checked =Convert.ToBoolean(dt.Rows[0]["SCS_VENDOR"].ToString());
                  chkRFI.Checked =Convert.ToBoolean(dt.Rows[0]["SCS_RFI"].ToString());
                  chkRFM.Checked =Convert.ToBoolean(dt.Rows[0]["SCS_RFM"].ToString());
                  chkRFD.Checked =Convert.ToBoolean(dt.Rows[0]["SCS_RFD"].ToString());


                if (str == "VIEW")
                {
                    btnSubmit.Visible = false;
                }
            }
            if (str == "MOD")
            {
                CommonClasses.SetModifyLock("SYSTEM_CONFIG_SETTING", "MODIFY", "SCS_CODE", mlCode);
            }
        }
        catch (Exception ex)
        {
            CommonClasses.SendError("Sale Order Type Master", "ViewRec", ex.Message);
        }
    }
    #endregion ViewRec

    #region btnSubmit_Click
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        SaveRec();
    }
    #endregion

    

    #region SaveRec
    bool SaveRec()
    {
        bool result = false;
        
            SqlConnection con = null;
            DatabaseAccessLayer DL_DBAccess = new DatabaseAccessLayer();
            string connStr = DatabaseAccessLayer.ConnectionString;
            con = new SqlConnection(connStr);
            con.Open();

            SqlTransaction trans = con.BeginTransaction();
                try
                {

                    string sql = @"   UPDATE SYSTEM_CONFIG_SETTING  SET SCS_COMP_ID=@SCS_COMP_ID,
                                       SCS_INTRANSIT=@SCS_INTRANSIT,SCS_VENDOR=@SCS_VENDOR,SCS_RFI=@SCS_RFI,SCS_RFM=@SCS_RFM,SCS_RFD=@SCS_RFD";

                    SqlCommand cmd = new SqlCommand(sql, con, trans);
                    cmd.Parameters.AddWithValue("@SCS_COMP_ID", Session["CompanyId"]);
                     
                    cmd.Parameters.AddWithValue("@SCS_INTRANSIT", chkIntransit.Checked);
                    cmd.Parameters.AddWithValue("@SCS_VENDOR", chkVendor.Checked);
                    cmd.Parameters.AddWithValue("@SCS_RFI", chkRFI.Checked);
                    cmd.Parameters.AddWithValue("@SCS_RFM", chkRFM.Checked);
                    cmd.Parameters.AddWithValue("@SCS_RFD", chkRFD.Checked);

                    int rows = cmd.ExecuteNonQuery();


                    trans.Commit();
                    con.Close();
           
                    string Code = CommonClasses.GetMaxId("Select Max(SCS_CODE) from SYSTEM_CONFIG_SETTING");
                    CommonClasses.WriteLog("System Configration", "Save", "System Configration", Convert.ToString(Code), Convert.ToInt32(Code), Convert.ToInt32(Session["CompanyId"]), Convert.ToInt32(Session["CompanyCode"]), (Session["Username"].ToString()), Convert.ToInt32(Session["UserCode"]));
                    result = true;
                    Response.Redirect("~/Admin/Default.aspx", false);
                
            
        }
        catch (Exception ex)
        {
            CommonClasses.SendError("System Configration", "SaveRec", ex.Message);
        }
        return result;
    }
    #endregion
}
