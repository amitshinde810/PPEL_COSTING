using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;

public partial class Admin_Add_UserWiseDept : System.Web.UI.Page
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
                        LoadUser();
                        LoadchkStore();


                    }
                    catch (Exception ex)
                    {
                        CommonClasses.SendError("User Department", "Imgclose_Click", ex.Message);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            CommonClasses.SendError("User Department", "Imgclose_Click", ex.Message);
        }
    }
    #endregion

    #region LoadUser
    protected void LoadUser()
    {
        DataTable dtOwner = new DataTable();
        dtOwner = CommonClasses.Execute("SELECT distinct UM_CODE,UM_NAME from USER_MASTER where ES_DELETE=0 and UM_CM_ID='" + Session["CompanyId"] + "' ORDER BY UM_NAME");
        ddlUserlevel.DataSource = dtOwner;
        ddlUserlevel.DataTextField = "UM_NAME";
        ddlUserlevel.DataValueField = "UM_CODE";
        ddlUserlevel.DataBind();
        ddlUserlevel.Items.Insert(0, new ListItem("Select Owner Name", "0"));
    }
    #endregion LoadOwner

    #region LoadchkStore
    public void LoadchkStore()
    {
        DataTable dtStore = CommonClasses.Execute(" SELECT DISTINCT DM_CODE	,DM_NAME  FROM DEPARTMENT_MASTER  where ES_DELETE=0");
        for (int i = 0; i < dtStore.Rows.Count; i++)
        {
            ListItem item = new ListItem();
            item.Text = dtStore.Rows[i]["DM_NAME"].ToString();
            item.Value = dtStore.Rows[i]["DM_CODE"].ToString();
            item.Selected = false;
            chkItems.Items.Add(item);
        }
    }
    #endregion

    #region btnCancel_Click
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        try
        {
             
                CancelRecord();
            
        }
        catch (Exception ex)
        {
            CommonClasses.SendError("Currency Order", "btnCancel_Click", ex.Message.ToString());
        }
    }

    private bool CheckValid()
    {
        bool flag = false;
        try
        {

            if (ddlUserlevel.SelectedIndex <= 0)
            {
                flag = false;
            }
            else
            {
                flag = true;
            }
        }
        catch (Exception Ex)
        {
            CommonClasses.SendError("User Department", "CheckValid", Ex.Message);
        }
        return flag;
    }

    private void CancelRecord()
    {
        try
        {

            Response.Redirect("~/Admin/Default.aspx", false);
        }
        catch (Exception ex)
        {
            CommonClasses.SendError("User Department", "btnCancel_Click", ex.Message);
        }
    }
    #endregion

    #region btnClose_Click
    protected void btnClose_Click(object sender, EventArgs e)
    {
        CancelRecord();
    }
    #endregion btnClose_Click

    #region btnSubmit_Click
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (ddlUserlevel.SelectedValue == "0")
        {
            PanelMsg.Visible = true;
            lblmsg.Text = "Please selec user";
            ScriptManager.RegisterStartupScript(this, GetType(), "displayalertmessage", "Showalert();", true);
            ddlUserlevel.Focus();
            return;
        }

        Boolean flag = false;
        for (int i = 0; i < chkItems.Items.Count; i++)
        {
            if (chkItems.Items[i].Selected)
            {
                flag = true;
            }
        }
        if (flag)
        {
            SaveRec();
        }
        else
        {
            PanelMsg.Visible = true;
            lblmsg.Text = "Please select Deprtment";
            ScriptManager.RegisterStartupScript(this, GetType(), "displayalertmessage", "Showalert();", true);

            return;
        }

    }
    #endregion

    #region ViewRec
    private void ViewRec(string str)
    {
        try
        {


            DataTable dtStoreSelect = CommonClasses.Execute("SELECT * FROM USER_DEPARTMENT WHERE UM_CODE= '" + ddlUserlevel.SelectedValue + "'");


            if (dtStoreSelect.Rows.Count > 0)
            {


                for (int j = 0; j < dtStoreSelect.Rows.Count; j++)
                {
                    foreach (ListItem li in chkItems.Items)
                    {
                        if (li.Value.ToString() == dtStoreSelect.Rows[j]["DEPT_CODE"].ToString())
                        {
                            li.Selected = true;
                        }
                    }
                }
            }
            else
            {
                chkItems.Items.Clear();
                LoadchkStore();
            }

            if (str == "VIEW")
            {

                btnSubmit.Visible = false;
            }

            if (str == "MOD")
            {
                CommonClasses.SetModifyLock("USER_MASTER", "MODIFY", "UM_CODE", Convert.ToInt32(ViewState["mlCode"].ToString()));
            }
        }
        catch (Exception ex)
        {
            CommonClasses.SendError("User Department", "ViewRec", ex.Message);
        }
    }
    #endregion ViewRec

    #region SaveRec
    bool SaveRec()
    {
        bool result = false;
        PanelMsg.Visible = false;
        try
        {

            CommonClasses.Execute1("DELETE FROM  USER_DEPARTMENT  where UM_CODE='" + ddlUserlevel.SelectedValue + "' ");

            for (int i = 0; i < chkItems.Items.Count; i++)
            {
                if (chkItems.Items[i].Selected)
                {
                    CommonClasses.Execute1("INSERT INTO USER_DEPARTMENT (UM_CODE,DEPT_CODE) VALUES ('" + ddlUserlevel.SelectedValue + "' , '" + chkItems.Items[i].Value.ToString() + "')");
                }
            }
            Response.Redirect("~/Admin/Default.aspx", false);

        }
        catch (Exception ex)
        {
            CommonClasses.SendError("User Department", "SaveRec", ex.Message);
        }
        return result;
    }
    #endregion

    #region Setvalues
    public bool Setvalues()
    {
        bool res = false;
        return res;
    }
    #endregion Setvalues

    #region GetValues
    public bool GetValues(string str)
    {
        bool res = false;
        return res;
    }
    #endregion GetValues

    #region GetIP4Address
    string GetIP4Address()
    {
        string IP4Address = String.Empty;
        try
        {
            foreach (IPAddress IPA in Dns.GetHostAddresses(Dns.GetHostName()))
            {
                if (IPA.AddressFamily.ToString() == "InterNetwork")
                {
                    IP4Address = IPA.ToString();
                    break;
                }
            }
            return IP4Address;
        }
        catch (Exception ex)
        {
            CommonClasses.SendError("User Department", "GetIP4Address", ex.Message);
            return IP4Address;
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
            CommonClasses.SendError("User Department", "ShowMessage", Ex.Message);
            return false;
        }
    }
    #endregion

    protected void chkItems_SelectedIndexChanged(object sender, EventArgs e)
    {
    }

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
    protected void ddlUserlevel_SelectedIndexChanged(object sender, EventArgs e)
    {
        ViewRec("a");
    }
}
