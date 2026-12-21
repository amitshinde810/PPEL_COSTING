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

        // Check duplicate process name
        if (IsProcessNameExists(companyCode))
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

    bool IsProcessNameExists(int companyCode)
    {
        string sql = @"SELECT COUNT(*)
                   FROM COSTING_PROCESS_MASTER
                   WHERE LTRIM(RTRIM(Name)) = @Name
                   AND companyCode = @companyCode
                   AND Esdelete = 0";

        if (mode == "EDIT")
        {
            sql += " AND processid <> @processid";
        }

        using (SqlConnection con = new SqlConnection(conString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
            cmd.Parameters.AddWithValue("@companyCode", companyCode);

            if (mode == "EDIT")
            {
                cmd.Parameters.AddWithValue("@processid", Convert.ToInt32(ViewState["processid"]));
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
                string sql = @"INSERT INTO COSTING_PROCESS_MASTER
                       (Name, companyCode, Esdelete, modify, Active, createdby)
                       VALUES
                       (@Name, @companyCode, 0, 0, @Active, @createdby)";


                using (SqlCommand cmd = new SqlCommand(sql, con, trans))
                {
                    cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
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

            Response.Redirect("~/COSTING/VIEW/ProcessMaster.aspx");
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
                DataTable dtOld = CommonClasses.Execute("select * from  COSTING_PROCESS_MASTER WHERE processid='" + ViewState["processid"].ToString() + "'");

                string sql = @"UPDATE COSTING_PROCESS_MASTER SET
                       Name=@Name, 
                       Active=@Active
                       WHERE processid=@processid AND Esdelete=0";

                using (SqlCommand cmd = new SqlCommand(sql, con, trans))
                {
                    cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@processid", ViewState["processid"]);
                    cmd.Parameters.AddWithValue("@Active", chkActive.Checked);


                    cmd.ExecuteNonQuery();
                    trans.Commit();
                    DataTable dtNew = CommonClasses.Execute("select * from  COSTING_PROCESS_MASTER WHERE processid='" + ViewState["processid"].ToString() + "'");

                    AuditTrail.SaveDifferences(con, trans, dtOld, dtNew, Session["UserCode"].ToString(), Session["UserName"].ToString(), "Process Master",
               this.Page.Title, "COSTING_PROCESS_MASTER", ViewState["processid"].ToString());

                }
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }
        Response.Redirect("~/COSTING/VIEW/ProcessMaster.aspx");
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/COSTING/VIEW/ProcessMaster.aspx");
    }
}