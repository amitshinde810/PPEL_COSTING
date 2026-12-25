using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class COSTING_ADD_StdProdMasterEntry : System.Web.UI.Page
{
    string conString = ConfigurationManager.ConnectionStrings["CONNECT_TO_ERP"].ConnectionString;
    string mode = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        mode = Request.QueryString["mode"];

        if (!IsPostBack)
        {
            lblmsg.Text = ""; PanelMsg.Visible = false;
            loadunit();
            loadplant();
            if (mode == "ADD")
            {
            }
            else if (mode == "EDIT" || mode == "VIEW")
            {
                if (Request.QueryString["id"] != null)
                {
                    LoadData(Request.QueryString["id"]);
                }
            }

            SetMode();
        }
    }

    void SetMode()
    {
        if (mode == "ADD")
        {
            lblmsg.Text = "Add Std Prod";
            btnSubmit.Visible = true; 
        }
        else if (mode == "EDIT")
        {
            lblmsg.Text = "Edit Std Prod";
            btnSubmit.Visible = true;
        }
        else if (mode == "VIEW")
        {
            lblmsg.Text = "View Std Prod";
            btnSubmit.Visible = false; 
            txtstdProd.ReadOnly = true;
            ddlItem.Enabled = false;
            ddlProcess.Enabled = false;  
        }
    }

    void loadunit()
    {
        DataTable dt = new DataTable();
        dt = CommonClasses.Execute("SELECT PROCESSID,NAME FROM COSTING_PROCESS_MASTER WHERE ESDELETE=0 AND ACTIVE=1");
        ddlProcess.DataSource = dt;
        ddlProcess.DataTextField = "NAME";
        ddlProcess.DataValueField = "PROCESSID";
        ddlProcess.DataBind();
        ddlProcess.Items.Insert(0, new ListItem("Select Process", "0"));
    }

    void loadplant()
    {
        DataTable dt = new DataTable();
        dt = CommonClasses.Execute("select I_CODE,I_CODENO +' '+I_NAME  AS I_CODENO from ITEM_MASTER where I_CAT_CODE=-2147483648  AND ES_DELETE=0  ");
        ddlItem.DataSource = dt;
        ddlItem.DataTextField = "I_CODENO";
        ddlItem.DataValueField = "I_CODE";
        ddlItem.DataBind();
        ddlItem.Items.Insert(0, new ListItem("Select Item", "0"));


    }

    void LoadData(string id)
    {
        string sql = "SELECT * FROM COSTING_STD_PROD_MASTER WHERE stdProdid=@id AND Esdelete=0";

        using (SqlConnection con = new SqlConnection(conString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            cmd.Parameters.AddWithValue("@id", id);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                ViewState["stdProdid"] = dr["stdProdid"].ToString();
                txtstdProd.Text = dr["stdprod"].ToString();
                ddlProcess.SelectedValue = dr["processid"].ToString();
                ddlItem.SelectedValue = dr["item"].ToString();
                //chkActive.Checked = Convert.ToBoolean(dr["Active"]);
            }
            else
            {
                Response.Redirect("~/COSTING/VIEW/StdProdMaster.aspx");
            }

            dr.Close();
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
         
        if (txtstdProd.Text.Trim() == "")
        {
            lblmsg.Text = "Please enter Rate";
            PanelMsg.Visible = true;
            return;
        }

        if (ddlProcess.SelectedValue == "0")
        {
            lblmsg.Text = "Please select process";
            PanelMsg.Visible = true;
            return;
        }
        if (ddlItem.SelectedValue == "0")
        {
            lblmsg.Text = "Please select Item";
            PanelMsg.Visible = true;
            return;
        }
        int companyCode = Convert.ToInt32(Session["CompanyCode"]);
        if (IsExists(companyCode))
        {
            lblmsg.Text = "Process Name for Same Item is already exists.";
            PanelMsg.Visible = true;
            return;
        }

        if (mode == "ADD")
        {
            InsertData(companyCode);
        }
        else if (mode == "EDIT")
        {
            UpdateData(companyCode);
        }
    }
    bool IsExists(int companyCode)
    {
        string sql = @"SELECT COUNT(*)
                   FROM COSTING_STD_PROD_MASTER
                   WHERE processid = @processid AND  item=@item
                   AND companyCode = @companyCode
                   AND Esdelete = 0";

        if (mode == "EDIT")
        {
            sql += " AND stdProdid <> @stdProdid";
        }

        using (SqlConnection con = new SqlConnection(conString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {

            cmd.Parameters.AddWithValue("@companyCode", companyCode);
            cmd.Parameters.AddWithValue("@processid", ddlProcess.SelectedValue);
            cmd.Parameters.AddWithValue("@item", ddlItem.SelectedValue);

            if (mode == "EDIT")
            {
                cmd.Parameters.AddWithValue("@stdProdid", Convert.ToInt32(ViewState["stdProdid"]));
            }

            con.Open();

            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }
    }
    void InsertData(int companyCode)
    {
        using (SqlConnection con = new SqlConnection(conString))
        {
            con.Open();
            SqlTransaction trans = con.BeginTransaction();
            try
            {
                string sql = @"INSERT INTO COSTING_STD_PROD_MASTER
                       (processid, item,stdprod,companyCode,  Esdelete, modify, Active, createdby)
                       VALUES
                       (@processid, @item,@stdprod,@companyCode , 0, 0, 1, @createdby)";


                using (SqlCommand cmd = new SqlCommand(sql, con, trans))
                {
                    cmd.Parameters.AddWithValue("@companyCode", companyCode);
                    cmd.Parameters.AddWithValue("@processid", ddlProcess.SelectedValue);
                    cmd.Parameters.AddWithValue("@item", ddlItem.SelectedValue);
                    cmd.Parameters.AddWithValue("@stdprod", txtstdProd.Text);

                    int createdby = 0;
                    if (Session["UserCode"] != null)
                        int.TryParse(Session["UserCode"].ToString(), out createdby);

                    cmd.Parameters.AddWithValue("@createdby", createdby);

                    cmd.ExecuteNonQuery();
                    trans.Commit();
                }
            }

            catch
            {
                trans.Rollback();
                throw;
            }

            Response.Redirect("~/COSTING/VIEW/StdProdMaster.aspx");
        }
    }

    void UpdateData(int companyCode)
    {

        using (SqlConnection con = new SqlConnection(conString))
        {
            con.Open();
            SqlTransaction trans = con.BeginTransaction();
            try
            {
                DataTable dtOld = CommonClasses.Execute("select * from  COSTING_STD_PROD_MASTER WHERE stdProdid='" + ViewState["stdProdid"].ToString() + "'");

                string sql = @"UPDATE COSTING_STD_PROD_MASTER SET
                       processid=@processid,  item=@item,stdprod=@stdprod 
                       WHERE stdProdid=@stdProdid AND Esdelete=0";
                using (SqlCommand cmd = new SqlCommand(sql, con, trans))
                {
                    cmd.Parameters.AddWithValue("@companyCode", companyCode);
                    cmd.Parameters.AddWithValue("@processid", ddlProcess.SelectedValue);
                    cmd.Parameters.AddWithValue("@item", ddlItem.SelectedValue);
                    cmd.Parameters.AddWithValue("@stdprod", txtstdProd.Text);
                    cmd.Parameters.AddWithValue("@stdProdid", ViewState["stdProdid"].ToString());
                    cmd.ExecuteNonQuery();
                    trans.Commit();
                    DataTable dtNew = CommonClasses.Execute("select * from  COSTING_STD_PROD_MASTER WHERE stdProdid='" + ViewState["stdProdid"].ToString() + "'");

                    AuditTrail.SaveDifferences(con, trans, dtOld, dtNew, Session["UserCode"].ToString(), Session["UserName"].ToString(), "Std Prod Master",
               this.Page.Title, "COSTING_STD_PROD_MASTER", ViewState["stdProdid"].ToString());

                }
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }
        Response.Redirect("~/COSTING/VIEW/StdProdMaster.aspx");
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/COSTING/VIEW/StdProdMaster.aspx");
    }

    #region btnClose_Click
    protected void btnClose_Click(object sender, EventArgs e)
    {
        
    }
    #endregion btnClose_Click

    protected void btnOk_Click(object sender, EventArgs e)
    {
        
    }
    protected void btnCancel1_Click(object sender, EventArgs e)
    {
    }
}
