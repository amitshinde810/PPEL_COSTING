using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class COSTING_ADD_ProcessMasterEntry : System.Web.UI.Page
{
    string conString = ConfigurationManager.ConnectionStrings["CONNECT_TO_ERP"].ConnectionString;
    string mode = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        mode = Request.QueryString["mode"];

        if (!IsPostBack)
        {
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
            lblTitle.Text = "Add Process";
            btnSave.Visible = true;
            chkActive.Checked = true;
        }
        else if (mode == "EDIT")
        {
            lblTitle.Text = "Edit Process";
            btnSave.Visible = true;
        }
        else if (mode == "VIEW")
        {
            lblTitle.Text = "View Process";
            btnSave.Visible = false;

            txtName.ReadOnly = true; 
            chkActive.Enabled = false;
        }
    }

    void LoadData(string id)
    {
        string sql = "SELECT * FROM COSTING_PROCESS_MASTER WHERE processid=@id AND Esdelete=0";

        using (SqlConnection con = new SqlConnection(conString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            cmd.Parameters.AddWithValue("@id", id);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                ViewState["processid"] = dr["processid"].ToString();
                txtName.Text = dr["Name"].ToString();
                chkActive.Checked = Convert.ToBoolean(dr["Active"]);
            }
            else
            {
                Response.Redirect("~/COSTING/VIEW/ProcessMaster.aspx");
            }

            dr.Close();
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (txtName.Text.Trim() == "")
        {
            lblMsg.Text = "Please enter Process Name.";
            return;
        }

        int companyCode = Convert.ToInt32(Session["CompanyCode"]);

        
        if (mode == "ADD")
        {
            InsertData(companyCode);
        }
        else if (mode == "EDIT")
        {
            UpdateData(companyCode);
        }
    }

    void InsertData(int companyCode)
    {
        string sql = @"INSERT INTO COSTING_PROCESS_MASTER
                       (Name, companyCode, Esdelete, modify, Active, createdby)
                       VALUES
                       (@Name, @companyCode, 0, 0, @Active, @createdby)";

        using (SqlConnection con = new SqlConnection(conString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
            cmd.Parameters.AddWithValue("@companyCode", companyCode);
            cmd.Parameters.AddWithValue("@Active", chkActive.Checked);

            int createdby = 0;
            if (Session["UserCode"] != null)
                int.TryParse(Session["UserCode"].ToString(), out createdby);

            cmd.Parameters.AddWithValue("@createdby", createdby);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        Response.Redirect("~/COSTING/VIEW/ProcessMaster.aspx");
    }

    void UpdateData(int companyCode)
    {
        string sql = @"UPDATE COSTING_PROCESS_MASTER SET
                       Name=@Name, 
                       Active=@Active
                       WHERE processid=@processid AND Esdelete=0";

        using (SqlConnection con = new SqlConnection(conString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
            cmd.Parameters.AddWithValue("@processid", ViewState["processid"]);
            cmd.Parameters.AddWithValue("@Active", chkActive.Checked); 

            con.Open();
            cmd.ExecuteNonQuery();
        }

        Response.Redirect("~/COSTING/VIEW/ProcessMaster.aspx");
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/COSTING/VIEW/ProcessMaster.aspx");
    }
}