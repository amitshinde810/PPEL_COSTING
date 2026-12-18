using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class COSTING_VIEW_ElementMaster : System.Web.UI.Page
{

    string conString = ConfigurationManager.ConnectionStrings["CONNECT_TO_ERP"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindGrid();
        }
    }

    void BindGrid()
    {
        string sql = "SELECT elementid, Name, companyCode,type, Esdelete,PLANT_NAME, COSTING_ELEMENT_MASTER.modify, Active, createddate, createdby ,UM_NAME ,I_UOM_NAME  " +
                     "FROM COSTING_ELEMENT_MASTER INNER JOIN USER_MASTER ON UM_CODE=createdby INNER JOIN PLANT_MASTER ON PLANT_ID=plant INNER JOIN ITEM_UNIT_MASTER ON I_UOM_CODE=unit WHERE COSTING_ELEMENT_MASTER.Esdelete=0 ORDER BY createddate DESC";

        if (txtSearch.Text.Trim() != "")
        {
            sql = "SELECT elementid, Name, companyCode, Esdelete,PLANT_NAME, COSTING_ELEMENT_MASTER.modify, Active, createddate, createdby ,UM_NAME ,I_UOM_NAME " +
                  "FROM COSTING_ELEMENT_MASTER INNER JOIN USER_MASTER ON UM_CODE=createdby INNER JOIN PLANT_MASTER ON PLANT_ID=plant INNER JOIN ITEM_UNIT_MASTER ON I_UOM_CODE=unit  WHERE COSTING_ELEMENT_MASTER.Esdelete=0 AND (Name LIKE @Search OR PLANT_NAME LIKE @Search OR I_UOM_NAME LIKE @Search) ORDER BY createddate DESC";
        }

        using (SqlConnection con = new SqlConnection(conString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            if (txtSearch.Text.Trim() != "")
            {
                cmd.Parameters.AddWithValue("@Search", "%" + txtSearch.Text.Trim() + "%");
            }

            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvProcess.DataSource = dt;
                gvProcess.DataBind();
            }
        }
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/COSTING/ADD/ElementMasterEntry.aspx?mode=ADD");
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        BindGrid();
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtSearch.Text = "";
        BindGrid();
    }

    protected void gvProcess_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
    {
        int processid;

        if (!int.TryParse(Convert.ToString(e.CommandArgument), out processid))
            return;

        if (e.CommandName == "VIEW")
        {

            Response.Redirect("~/COSTING/ADD/ElementMasterEntry.aspx?mode=VIEW&id=" + processid);
        }
        else if (e.CommandName == "EDIT")
        {
            Response.Redirect("~/COSTING/ADD/ElementMasterEntry.aspx?mode=EDIT&id=" + processid);
        }
        else if (e.CommandName == "DELETE")
        {
            DeleteProcess(processid);
            BindGrid();
        }
    }

    void DeleteProcess(int processid)
    {
        using (SqlConnection con = new SqlConnection(conString))
        using (SqlCommand cmd = new SqlCommand(
            "UPDATE COSTING_ELEMENT_MASTER SET Esdelete=1 WHERE elementid=@id", con))
        {
            cmd.Parameters.AddWithValue("@id", processid);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        lblMsg.Text = "Process deleted successfully.";
    }
}

