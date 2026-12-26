using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;


public partial class COSTING_VIEW_ViewElementCost : System.Web.UI.Page
{
    static string right = "";
    string conString = ConfigurationManager.ConnectionStrings["CONNECT_TO_ERP"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            right = CommonClasses.GetUserRightsForMenu(Convert.ToInt32(Session["UserCode"]).ToString(), "350");
            if (int.Parse(right.Substring(1, 1)) == 0)
            {
                lblMsg.Text = "You Have No Rights For View";
                return;
            }
            BindGrid();
        }
    }

    void BindGrid()
    {
        string sql = " SELECT   ROW_NUMBER() OVER (ORDER BY elementCostdId DESC) AS SrNo, elementCostdId, EntryNo,Entrydate,  COSTING_ELEMENT_COST_MASTER.companyCode,  PLANT_NAME, COSTING_ELEMENT_COST_MASTER.modify,   COSTING_ELEMENT_COST_MASTER.createddate, COSTING_ELEMENT_COST_MASTER.createdby ,UM_NAME  " +
                     "  FROM COSTING_ELEMENT_COST_MASTER INNER JOIN USER_MASTER ON UM_CODE=createdby     inner join PLANT_MASTER on PLANT_ID=PlantId WHERE COSTING_ELEMENT_COST_MASTER.Esdelete=0  ";

        if (txtSearch.Text.Trim() != "")
        {
            sql = sql + " AND (   EntryNo LIKE @Search  OR  Entrydate LIKE @Search   OR  PLANT_NAME LIKE @Search  OR  UM_NAME LIKE @Search )";
        }
        sql = sql + "   ORDER BY COSTING_ELEMENT_COST_MASTER.elementCostdId DESC";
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
        if (int.Parse(right.Substring(3, 1)) == 0)
        {
            lblMsg.Text = "You Have No Rights For Add New";
            return;
        }
        else
        {
            Response.Redirect("~/COSTING/ADD/AddElementCost.aspx?mode=ADD");
        }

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
        try
        {
            int processid;

            if (!int.TryParse(Convert.ToString(e.CommandArgument), out processid))
                return;

            if (e.CommandName == "VIEW")
            {
                if (int.Parse(right.Substring(1, 1)) == 0)
                {
                    lblMsg.Text = "You Have No Rights For Add New";
                    return;
                }
                else
                {
                    Response.Redirect("~/COSTING/ADD/AddElementCost.aspx?mode=VIEW&id=" + processid, false);
                }

            }
            else if (e.CommandName == "PROCESS_EDIT")
            {
                if (int.Parse(right.Substring(2, 1)) == 0)
                {
                    lblMsg.Text = "You Have No Rights For Add New";
                    return;
                }
                else
                {
                    Response.Redirect("~/COSTING/ADD/AddElementCost.aspx?mode=EDIT&id=" + processid, false);
                }

            }
            else if (e.CommandName == "PROCESS_DELETE")
            {
                if (int.Parse(right.Substring(4, 1)) == 0)
                {
                    lblMsg.Text = "You Have No Rights For Delete";
                    return;
                }
                else
                {
                    DeleteProcess(processid);
                }
                BindGrid();
            }
        }
        catch (Exception Ex)
        {
            CommonClasses.SendError("Process Master", "dgProcess_RowCommand", Ex.Message);
        }
    }

    protected void gvProcess_RowEditing(object sender, GridViewEditEventArgs e)
    {
        gvProcess.EditIndex = e.NewEditIndex;

        BindGrid();
    }

    void DeleteProcess(int processid)
    {
        using (SqlConnection con = new SqlConnection(conString))
        using (SqlCommand cmd = new SqlCommand("UPDATE COSTING_ELEMENT_COST_MASTER SET Esdelete=1 WHERE elementCostdId=@id", con))
        {
            cmd.Parameters.AddWithValue("@id", processid);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        lblMsg.Text = "Process deleted successfully.";
    }
}

