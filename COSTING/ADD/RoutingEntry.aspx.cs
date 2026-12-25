using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class COSTING_ADD_RoutingEntry : System.Web.UI.Page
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
            lblmsg.Text = "Add Routing";
            btnSubmit.Visible = true;
        }
        else if (mode == "EDIT")
        {
            lblmsg.Text = "Edit Routing";
            btnSubmit.Visible = true;
        }
        else if (mode == "VIEW")
        {
            lblmsg.Text = "View Routing";
            btnSubmit.Visible = false;

            ddlItem.Enabled = false;
        }
    }

    void loadunit()
    {
        DataTable dt = new DataTable();
        dt = CommonClasses.Execute("SELECT PROCESSID,NAME FROM COSTING_PROCESS_MASTER WHERE ESDELETE=0 AND ACTIVE=1");
        chkProcess.DataSource = dt;
        chkProcess.DataTextField = "NAME";
        chkProcess.DataValueField = "PROCESSID";
        chkProcess.DataBind();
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
        string sql = "SELECT * FROM COSTING_ROUTING_MASTER WHERE routingId=@id AND Esdelete=0";

        using (SqlConnection con = new SqlConnection(conString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            cmd.Parameters.AddWithValue("@id", id);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                ViewState["routingId"] = dr["routingId"].ToString();


                ddlItem.SelectedValue = dr["item"].ToString();

                string savedIds = dr["processid"].ToString();

                foreach (ListItem item in chkProcess.Items)
                {
                    if (savedIds.Split(',').Contains(item.Value))
                    {
                        item.Selected = true;
                    }
                }
                //chkActive.Checked = Convert.ToBoolean(dr["Active"]);
            }
            else
            {
                Response.Redirect("~/COSTING/VIEW/Routing.aspx");
            }

            dr.Close();
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {




        if (ddlItem.SelectedValue == "0")
        {
            lblmsg.Text = "Please select Item";
            PanelMsg.Visible = true;
            return;
        }
        int companyCode = Convert.ToInt32(Session["CompanyCode"]);
        if (IsExists(companyCode))
        {
            lblmsg.Text = "Item Name is already exists.";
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
                   FROM COSTING_ROUTING_MASTER
                   WHERE   item=@item
                   AND companyCode = @companyCode
                   AND Esdelete = 0";

        if (mode == "EDIT")
        {
            sql += " AND routingId <> @routingId";
        }

        using (SqlConnection con = new SqlConnection(conString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            cmd.Parameters.AddWithValue("@companyCode", companyCode);
            cmd.Parameters.AddWithValue("@item", ddlItem.SelectedValue);
            if (mode == "EDIT")
            {
                cmd.Parameters.AddWithValue("@routingId", Convert.ToInt32(ViewState["routingId"]));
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
                string sql = @"INSERT INTO COSTING_ROUTING_MASTER
                       ( Item,processid,companyCode,  Esdelete, modify, Active, createdby)
                       VALUES
                       ( @item,@processid,@companyCode , 0, 0, 1, @createdby)";


                string selectedIds = "";

                foreach (ListItem item in chkProcess.Items)
                {
                    if (item.Selected)
                    {
                        selectedIds += item.Value + ",";
                    }
                }

                selectedIds = selectedIds.TrimEnd(',');


                using (SqlCommand cmd = new SqlCommand(sql, con, trans))
                {
                    cmd.Parameters.AddWithValue("@companyCode", companyCode);
                    cmd.Parameters.AddWithValue("@processid", selectedIds);
                    cmd.Parameters.AddWithValue("@Item", ddlItem.SelectedValue);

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

            Response.Redirect("~/COSTING/VIEW/Routing.aspx");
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
                DataTable dtOld = CommonClasses.Execute("select * from  COSTING_ROUTING_MASTER WHERE routingId='" + ViewState["routingId"].ToString() + "'");

                string selectedIds = "";

                foreach (ListItem item in chkProcess.Items)
                {
                    if (item.Selected)
                    {
                        selectedIds += item.Value + ",";
                    }
                }

                selectedIds = selectedIds.TrimEnd(',');

                string sql = @"UPDATE COSTING_ROUTING_MASTER SET
                       processid=@processid,  item=@item 
                       WHERE routingId=@routingId AND Esdelete=0";
                using (SqlCommand cmd = new SqlCommand(sql, con, trans))
                {
                    cmd.Parameters.AddWithValue("@companyCode", companyCode);
                    cmd.Parameters.AddWithValue("@item", ddlItem.SelectedValue);
                    cmd.Parameters.AddWithValue("@processid", selectedIds);
                    cmd.Parameters.AddWithValue("@routingId", ViewState["routingId"].ToString());
                    cmd.ExecuteNonQuery();
                    trans.Commit();
                    DataTable dtNew = CommonClasses.Execute("select * from  COSTING_ROUTING_MASTER WHERE routingId='" + ViewState["routingId"].ToString() + "'");

                    AuditTrail.SaveDifferences(con, trans, dtOld, dtNew, Session["UserCode"].ToString(), Session["UserName"].ToString(), "Routing Master",
               this.Page.Title, "COSTING_ROUTING_MASTER", ViewState["routingId"].ToString());

                }
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }
        Response.Redirect("~/COSTING/VIEW/Routing.aspx");
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/COSTING/VIEW/Routing.aspx");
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
