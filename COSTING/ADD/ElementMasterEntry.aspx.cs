using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class COSTING_ADD_ElementMasterEntry : System.Web.UI.Page
{
    string conString = ConfigurationManager.ConnectionStrings["CONNECT_TO_ERP"].ConnectionString;
    string mode = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        mode = Request.QueryString["mode"];

        if (!IsPostBack)
        {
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
            lblTitle.Text = "Add Element";
            btnSave.Visible = true;
            chkActive.Checked = true;
        }
        else if (mode == "EDIT")
        {
            lblTitle.Text = "Edit Element";
            btnSave.Visible = true;
        }
        else if (mode == "VIEW")
        {
            lblTitle.Text = "View Element";
            btnSave.Visible = false;
            txtName.ReadOnly = true;
            txtRate.ReadOnly = true;
            ddlPlant.Enabled = false;
            ddlUnit.Enabled = false;
            ddlType.Enabled = false;
            chkActive.Enabled = false;
        }
    }

    void loadunit()
    {
        DataTable dt = new DataTable();
        dt = CommonClasses.Execute("select I_UOM_CODE,I_UOM_NAME from ITEM_UNIT_MASTER where ES_DELETE=0 ORDER BY I_UOM_NAME");
        ddlUnit.DataSource = dt;
        ddlUnit.DataTextField = "I_UOM_NAME";
        ddlUnit.DataValueField = "I_UOM_CODE";
        ddlUnit.DataBind();
        ddlUnit.Items.Insert(0, new ListItem("Select Unit", "0"));
    }

    void loadplant()
    {
        DataTable dt = new DataTable();
        dt = CommonClasses.Execute("SELECT top 4   PLANT_ID, PLANT_NAME FROM PLANT_MASTER");
        ddlPlant.DataSource = dt;
        ddlPlant.DataTextField = "PLANT_NAME";
        ddlPlant.DataValueField = "PLANT_ID";
        ddlPlant.DataBind();
        ddlPlant.Items.Insert(0, new ListItem("Select Plant", "0"));


    }
    void LoadData(string id)
    {
        string sql = "SELECT * FROM COSTING_ELEMENT_MASTER WHERE elementid=@id AND Esdelete=0";

        using (SqlConnection con = new SqlConnection(conString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            cmd.Parameters.AddWithValue("@id", id);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                ViewState["elementid"] = dr["elementid"].ToString();
                txtName.Text = dr["Name"].ToString();
                txtRate.Text = dr["rate"].ToString();
                ddlUnit.SelectedValue = dr["unit"].ToString();
                ddlType.SelectedValue = dr["type"].ToString();
                chkActive.Checked = Convert.ToBoolean(dr["Active"]);
            }
            else
            {
                Response.Redirect("~/COSTING/VIEW/ElementMaster.aspx");
            }

            dr.Close();
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (txtName.Text.Trim() == "")
        {
            lblMsg.Text = "Please enter Element Name.";
            return;
        }
        if (txtRate.Text.Trim() == "")
        {
            lblMsg.Text = "Please enter Rate";
            return;
        }
        
        if (ddlUnit.SelectedValue == "0")
        {
            lblMsg.Text = "Please select Unit";
            return;
        }
        int companyCode = Convert.ToInt32(Session["CompanyCode"]);
        if (IsExists(companyCode))
        {
            lblMsg.Text = "Process Name already exists.";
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
                   FROM COSTING_ELEMENT_MASTER
                   WHERE LTRIM(RTRIM(Name)) = @Name
                   AND companyCode = @companyCode
                   AND Esdelete = 0";

        if (mode == "EDIT")
        {
            sql += " AND elementid <> @elementid";
        }

        using (SqlConnection con = new SqlConnection(conString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
            cmd.Parameters.AddWithValue("@companyCode", companyCode);

            if (mode == "EDIT")
            {
                cmd.Parameters.AddWithValue("@elementid", Convert.ToInt32(ViewState["elementid"]));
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
                string sql = @"INSERT INTO COSTING_ELEMENT_MASTER
                       (Name, companyCode,rate,unit,type, Esdelete, modify, Active, createdby)
                       VALUES
                       (@Name, @companyCode,@rate,@unit,@type, 0, 0, @Active, @createdby)";


                using (SqlCommand cmd = new SqlCommand(sql, con, trans))
                {
                    cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@rate", txtRate.Text.Trim());
                    cmd.Parameters.AddWithValue("@type", ddlType.Text.Trim());
                    cmd.Parameters.AddWithValue("@unit", ddlUnit.Text.Trim()); 
                    cmd.Parameters.AddWithValue("@companyCode", companyCode);
                    cmd.Parameters.AddWithValue("@Active", chkActive.Checked);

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

            Response.Redirect("~/COSTING/VIEW/ElementMaster.aspx");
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
                DataTable dtOld = CommonClasses.Execute("select * from  COSTING_ELEMENT_MASTER WHERE elementid='" + ViewState["elementid"].ToString() + "'");

                string sql = @"UPDATE COSTING_ELEMENT_MASTER SET
                       Name=@Name,  rate=@rate,unit=@unit, Active=@Active, type=@type
                       WHERE elementid=@elementid AND Esdelete=0";
                using (SqlCommand cmd = new SqlCommand(sql, con, trans))
                {
                    cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@rate", txtRate.Text.Trim());
                    cmd.Parameters.AddWithValue("@unit", ddlUnit.Text.Trim());
                    cmd.Parameters.AddWithValue("@type", ddlType.Text.Trim());
                    cmd.Parameters.AddWithValue("@elementid", ViewState["elementid"]);
                    cmd.Parameters.AddWithValue("@Active", chkActive.Checked);  
                    cmd.ExecuteNonQuery();
                    trans.Commit();
                    DataTable dtNew = CommonClasses.Execute("select * from  COSTING_ELEMENT_MASTER WHERE elementid='" + ViewState["elementid"].ToString() + "'");

                    AuditTrail.SaveDifferences(con, trans, dtOld, dtNew, Session["UserCode"].ToString(), Session["UserName"].ToString(), "Element Master",
               this.Page.Title, "COSTING_ELEMENT_MASTER", ViewState["elementid"].ToString());

                }
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }
        Response.Redirect("~/COSTING/VIEW/ElementMaster.aspx");
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/COSTING/VIEW/ElementMaster.aspx");
    }
}
